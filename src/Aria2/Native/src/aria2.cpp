// A C ABI over aria2's C++ API (include/aria2/aria2.h), consumed by Aria2/Interop/NativeMethods.cs.
//
// Conventions:
//   * No export lets a C++ exception escape: unwinding into .NET is undefined behavior. Failures are
//     reported as -1 (for aria2-style status codes and counts) or nullptr.
//   * Strings and arrays handed out are malloc'd and owned by the caller, who releases them with the
//     matching Free* export.
//   * Struct layouts and enum values must match Aria2/Interop/NativeTypes.cs.

#include <aria2/aria2.h>

#include <algorithm>
#include <cstdint>
#include <cstdlib>
#include <cstring>
#include <new>
#include <span>
#include <string>
#include <string_view>
#include <vector>

#ifdef _WIN32
#define API extern "C" __declspec(dllexport)
#else
#define API extern "C" __attribute__((visibility("default")))
#endif

// Defined in BtStats.cpp.
int32_t CountSeeders(aria2::Session* session, aria2::A2Gid gid);

namespace {

// ---- Types shared with C# ----

struct NativeKeyVal {
    char* key;
    char* value;
};

struct NativeUriData {
    char* uri;
    int32_t status;
};

struct NativeFileData {
    int32_t index;
    char* path;
    int64_t length;
    int64_t completedLength;
    int32_t selected;
    NativeUriData* uris;
    int32_t urisCount;
};

// aria2's announce list is a list of tiers; it is flattened into announceUris, with the length of
// each tier in tierSizes.
struct NativeBtMetaInfoData {
    char** announceUris;
    int32_t* tierSizes;
    int32_t tierCount;
    int32_t announceUrisCount;
    char* comment;
    int64_t creationDate;
    int32_t mode;
    char* name;
};

struct NativeGlobalStat {
    int32_t downloadSpeed;
    int32_t uploadSpeed;
    int32_t numActive;
    int32_t numWaiting;
    int32_t numStopped;
};

using NativeDownloadEventCallback = int32_t (*)(void* session, int32_t event, uint64_t gid, void* userData);

// The C# enums pass these values straight through.
static_assert(aria2::EVENT_ON_DOWNLOAD_START == 1 && aria2::EVENT_ON_BT_DOWNLOAD_COMPLETE == 6);
static_assert(aria2::RUN_DEFAULT == 0 && aria2::RUN_ONCE == 1);
static_assert(aria2::OFFSET_MODE_SET == 0 && aria2::OFFSET_MODE_END == 2);
static_assert(aria2::URI_USED == 0 && aria2::URI_WAITING == 1);
static_assert(aria2::BT_FILE_MODE_NONE == 0 && aria2::BT_FILE_MODE_MULTI == 2);
static_assert(aria2::DOWNLOAD_ACTIVE == 0 && aria2::DOWNLOAD_REMOVED == 5);

// ---- Sessions ----

// The handle C# holds as its "session". It owns the aria2 session and the C# event callback, which is
// invoked through OnDownloadEvent so the callback's type never needs to be cast to aria2's.
struct BridgeSession {
    aria2::Session* session = nullptr;
    NativeDownloadEventCallback callback = nullptr;
    void* userData = nullptr;
};

int OnDownloadEvent(aria2::Session*, aria2::DownloadEvent event, aria2::A2Gid gid, void* userData) {
    auto* bridge = static_cast<BridgeSession*>(userData);
    return bridge->callback(bridge, static_cast<int32_t>(event), gid, bridge->userData);
}

aria2::Session* AsSession(void* session) { return static_cast<BridgeSession*>(session)->session; }
aria2::DownloadHandle* AsHandle(void* handle) { return static_cast<aria2::DownloadHandle*>(handle); }

// ---- Boundary helpers ----

// Runs body, converting any exception into onError.
template <typename T, typename Body>
T Guarded(T onError, Body&& body) noexcept {
    try {
        return body();
    } catch (...) {
        return onError;
    }
}

// ---- Copying C# input to C++ ----

std::string OrEmpty(const char* s) { return s ? s : ""; }

template <typename T>
std::span<const T> AsSpan(const T* items, int32_t count) {
    return items && count > 0 ? std::span(items, static_cast<size_t>(count)) : std::span<const T>();
}

aria2::KeyVals ToKeyVals(const NativeKeyVal* options, int32_t count) {
    aria2::KeyVals kv;
    for (const auto& [key, value] : AsSpan(options, count)) kv.emplace_back(OrEmpty(key), OrEmpty(value));
    return kv;
}

std::vector<std::string> ToStrings(const char* const* items, int32_t count) {
    std::vector<std::string> strings;
    for (const char* item : AsSpan(items, count)) strings.push_back(OrEmpty(item));
    return strings;
}

// ---- Copying C++ output to caller-owned memory ----

// Zero-filled, so a partially built array can always be released with its Free* function.
template <typename T>
T* AllocArray(size_t count) {
    if (count == 0) return nullptr;
    auto* items = static_cast<T*>(std::calloc(count, sizeof(T)));
    if (!items) throw std::bad_alloc();
    return items;
}

char* CopyString(std::string_view s) {
    auto* copy = AllocArray<char>(s.size() + 1);
    std::memcpy(copy, s.data(), s.size());
    return copy;
}

char* CopyHex(std::string_view bytes) {
    constexpr char digits[] = "0123456789abcdef";
    auto* hex = AllocArray<char>(bytes.size() * 2 + 1);
    for (size_t i = 0; i < bytes.size(); ++i) {
        auto byte = static_cast<unsigned char>(bytes[i]);
        hex[i * 2] = digits[byte >> 4];
        hex[i * 2 + 1] = digits[byte & 0xF];
    }
    return hex;
}

uint64_t* CopyGids(const std::vector<aria2::A2Gid>& gids) {
    auto* copy = AllocArray<uint64_t>(gids.size());
    std::ranges::copy(gids, copy);
    return copy;
}

void FreeKeyVals(NativeKeyVal* options, size_t count) {
    if (!options) return;
    for (const auto& [key, value] : std::span(options, count)) {
        std::free(key);
        std::free(value);
    }
    std::free(options);
}

NativeKeyVal* CopyKeyVals(const aria2::KeyVals& kv) {
    auto* options = AllocArray<NativeKeyVal>(kv.size());
    try {
        for (size_t i = 0; i < kv.size(); ++i) options[i] = {CopyString(kv[i].first), CopyString(kv[i].second)};
    } catch (...) {
        FreeKeyVals(options, kv.size());
        throw;
    }
    return options;
}

void FreeFileDataFields(NativeFileData& file) {
    std::free(file.path);
    for (const auto& uri : AsSpan(file.uris, file.urisCount)) std::free(uri.uri);
    std::free(file.uris);
    file = {};
}

// On failure, out is left empty rather than partially filled.
void CopyFileData(const aria2::FileData& fd, NativeFileData& out) {
    out = {.index = fd.index,
           .length = fd.length,
           .completedLength = fd.completedLength,
           .selected = fd.selected ? 1 : 0,
           .urisCount = static_cast<int32_t>(fd.uris.size())};
    try {
        out.path = CopyString(fd.path);
        out.uris = AllocArray<NativeUriData>(fd.uris.size());
        for (size_t i = 0; i < fd.uris.size(); ++i) out.uris[i] = {CopyString(fd.uris[i].uri), static_cast<int32_t>(fd.uris[i].status)};
    } catch (...) {
        FreeFileDataFields(out);
        throw;
    }
}

void FreeFileDatas(NativeFileData* files, size_t count) {
    if (!files) return;
    for (auto& file : std::span(files, count)) FreeFileDataFields(file);
    std::free(files);
}

void FreeBtMetaInfoFields(NativeBtMetaInfoData& info) {
    for (char* uri : AsSpan(info.announceUris, info.announceUrisCount)) std::free(uri);
    std::free(info.announceUris);
    std::free(info.tierSizes);
    std::free(info.comment);
    std::free(info.name);
    info = {};
}

// On failure, out is left empty rather than partially filled.
void CopyBtMetaInfo(const aria2::BtMetaInfoData& info, NativeBtMetaInfoData& out) {
    size_t uriCount = 0;
    for (const auto& tier : info.announceList) uriCount += tier.size();

    out = {.tierCount = static_cast<int32_t>(info.announceList.size()),
           .announceUrisCount = static_cast<int32_t>(uriCount),
           .creationDate = static_cast<int64_t>(info.creationDate),
           .mode = static_cast<int32_t>(info.mode)};
    try {
        out.tierSizes = AllocArray<int32_t>(info.announceList.size());
        out.announceUris = AllocArray<char*>(uriCount);
        size_t next = 0;
        for (size_t t = 0; t < info.announceList.size(); ++t) {
            out.tierSizes[t] = static_cast<int32_t>(info.announceList[t].size());
            for (const auto& uri : info.announceList[t]) out.announceUris[next++] = CopyString(uri);
        }
        out.comment = CopyString(info.comment);
        out.name = CopyString(info.name);
    } catch (...) {
        FreeBtMetaInfoFields(out);
        throw;
    }
}

} // namespace

// ---- Library and session lifetime ----

API int32_t LibraryInit() {
    return Guarded(-1, [] { return aria2::libraryInit(); });
}

API int32_t LibraryDeinit() {
    return Guarded(-1, [] { return aria2::libraryDeinit(); });
}

// Returns nullptr on failure.
API void* SessionNew(const NativeKeyVal* options, int32_t optionsCount, int32_t keepRunning,
                     int32_t useSignalHandler, NativeDownloadEventCallback callback, void* userData) {
    return Guarded<void*>(nullptr, [&] {
        auto* bridge = new BridgeSession{.callback = callback, .userData = userData};

        aria2::SessionConfig config;
        config.keepRunning = keepRunning != 0;
        config.useSignalHandler = useSignalHandler != 0;
        if (callback) {
            config.downloadEventCallback = OnDownloadEvent;
            config.userData = bridge;
        }

        try {
            bridge->session = aria2::sessionNew(ToKeyVals(options, optionsCount), config);
        } catch (...) {
            delete bridge;
            throw;
        }

        if (!bridge->session) {
            delete bridge;
            return static_cast<BridgeSession*>(nullptr);
        }
        return bridge;
    });
}

API int32_t SessionFinal(void* session) {
    auto* bridge = static_cast<BridgeSession*>(session);
    int32_t result = Guarded(-1, [&] { return aria2::sessionFinal(bridge->session); });
    delete bridge;
    return result;
}

API int32_t Run(void* session, int32_t mode) {
    return Guarded(-1, [&] { return aria2::run(AsSession(session), static_cast<aria2::RUN_MODE>(mode)); });
}

API int32_t Shutdown(void* session, int32_t force) {
    return Guarded(-1, [&] { return aria2::shutdown(AsSession(session), force != 0); });
}

// ---- GIDs ----

API char* GidToHex(uint64_t gid) {
    return Guarded<char*>(nullptr, [&] { return CopyString(aria2::gidToHex(gid)); });
}

// Returns 0 (the null GID) if hex is not a valid GID.
API uint64_t HexToGid(const char* hex) {
    return Guarded<uint64_t>(0, [&] { return aria2::hexToGid(OrEmpty(hex)); });
}

API int32_t IsNull(uint64_t gid) {
    return aria2::isNull(gid) ? 1 : 0;
}

// ---- Adding and controlling downloads ----

API int32_t AddUri(void* session, uint64_t* gidOut, const char* const* uris, int32_t urisCount,
                   const NativeKeyVal* options, int32_t optionsCount, int32_t position) {
    return Guarded(-1, [&] {
        aria2::A2Gid gid = 0;
        int result = aria2::addUri(AsSession(session), &gid, ToStrings(uris, urisCount),
                                   ToKeyVals(options, optionsCount), position);
        if (gidOut) *gidOut = gid;
        return result;
    });
}

API int32_t AddMetalink(void* session, uint64_t** gidsOut, int32_t* gidsCountOut, const char* metalinkFile,
                        const NativeKeyVal* options, int32_t optionsCount, int32_t position) {
    return Guarded(-1, [&] {
        std::vector<aria2::A2Gid> gids;
        int result = aria2::addMetalink(AsSession(session), &gids, OrEmpty(metalinkFile),
                                        ToKeyVals(options, optionsCount), position);
        if (gidsOut) *gidsOut = CopyGids(gids);
        if (gidsCountOut) *gidsCountOut = static_cast<int32_t>(gids.size());
        return result;
    });
}

API int32_t AddTorrent(void* session, uint64_t* gidOut, const char* torrentFile, const char* const* webSeedUris,
                       int32_t webSeedUrisCount, const NativeKeyVal* options, int32_t optionsCount,
                       int32_t position) {
    return Guarded(-1, [&] {
        aria2::A2Gid gid = 0;
        int result = aria2::addTorrent(AsSession(session), &gid, OrEmpty(torrentFile),
                                       ToStrings(webSeedUris, webSeedUrisCount),
                                       ToKeyVals(options, optionsCount), position);
        if (gidOut) *gidOut = gid;
        return result;
    });
}

API int32_t GetActiveDownload(void* session, uint64_t** gidsOut) {
    return Guarded(-1, [&] {
        auto gids = aria2::getActiveDownload(AsSession(session));
        if (gidsOut) *gidsOut = CopyGids(gids);
        return static_cast<int32_t>(gids.size());
    });
}

API int32_t RemoveDownload(void* session, uint64_t gid, int32_t force) {
    return Guarded(-1, [&] { return aria2::removeDownload(AsSession(session), gid, force != 0); });
}

API int32_t PauseDownload(void* session, uint64_t gid, int32_t force) {
    return Guarded(-1, [&] { return aria2::pauseDownload(AsSession(session), gid, force != 0); });
}

API int32_t UnpauseDownload(void* session, uint64_t gid) {
    return Guarded(-1, [&] { return aria2::unpauseDownload(AsSession(session), gid); });
}

API int32_t ChangePosition(void* session, uint64_t gid, int32_t pos, int32_t how) {
    return Guarded(-1, [&] {
        return aria2::changePosition(AsSession(session), gid, pos, static_cast<aria2::OffsetMode>(how));
    });
}

API int32_t ChangeOption(void* session, uint64_t gid, const NativeKeyVal* options, int32_t optionsCount) {
    return Guarded(-1, [&] { return aria2::changeOption(AsSession(session), gid, ToKeyVals(options, optionsCount)); });
}

// ---- Global options and stats ----

API char* GetGlobalOption(void* session, const char* name) {
    return Guarded<char*>(nullptr, [&] { return CopyString(aria2::getGlobalOption(AsSession(session), OrEmpty(name))); });
}

API int32_t GetGlobalOptions(void* session, NativeKeyVal** optionsOut) {
    return Guarded(-1, [&] {
        auto kv = aria2::getGlobalOptions(AsSession(session));
        if (optionsOut) *optionsOut = CopyKeyVals(kv);
        return static_cast<int32_t>(kv.size());
    });
}

API int32_t ChangeGlobalOption(void* session, const NativeKeyVal* options, int32_t optionsCount) {
    return Guarded(-1, [&] { return aria2::changeGlobalOption(AsSession(session), ToKeyVals(options, optionsCount)); });
}

API void GetGlobalStat(void* session, NativeGlobalStat* statOut) {
    if (!statOut) return;
    *statOut = Guarded(NativeGlobalStat{}, [&] {
        auto stat = aria2::getGlobalStat(AsSession(session));
        return NativeGlobalStat{stat.downloadSpeed, stat.uploadSpeed, stat.numActive, stat.numWaiting, stat.numStopped};
    });
}

// ---- Download handles ----

// Returns nullptr if no download has this GID.
API void* GetDownloadHandle(void* session, uint64_t gid) {
    return Guarded<void*>(nullptr, [&] { return aria2::getDownloadHandle(AsSession(session), gid); });
}

API void DeleteDownloadHandle(void* handle) {
    aria2::deleteDownloadHandle(AsHandle(handle));
}

API int32_t DownloadHandleGetStatus(void* handle) {
    return Guarded<int32_t>(-1, [&] { return AsHandle(handle)->getStatus(); });
}

API int64_t DownloadHandleGetTotalLength(void* handle) {
    return Guarded<int64_t>(-1, [&] { return AsHandle(handle)->getTotalLength(); });
}

API int64_t DownloadHandleGetCompletedLength(void* handle) {
    return Guarded<int64_t>(-1, [&] { return AsHandle(handle)->getCompletedLength(); });
}

API int64_t DownloadHandleGetUploadLength(void* handle) {
    return Guarded<int64_t>(-1, [&] { return AsHandle(handle)->getUploadLength(); });
}

API char* DownloadHandleGetBitfieldHex(void* handle) {
    return Guarded<char*>(nullptr, [&] { return CopyHex(AsHandle(handle)->getBitfield()); });
}

API int32_t DownloadHandleGetDownloadSpeed(void* handle) {
    return Guarded(-1, [&] { return AsHandle(handle)->getDownloadSpeed(); });
}

API int32_t DownloadHandleGetUploadSpeed(void* handle) {
    return Guarded(-1, [&] { return AsHandle(handle)->getUploadSpeed(); });
}

API char* DownloadHandleGetInfoHashHex(void* handle) {
    return Guarded<char*>(nullptr, [&] { return CopyHex(AsHandle(handle)->getInfoHash()); });
}

API int64_t DownloadHandleGetPieceLength(void* handle) {
    return Guarded<int64_t>(-1, [&] { return static_cast<int64_t>(AsHandle(handle)->getPieceLength()); });
}

API int32_t DownloadHandleGetNumPieces(void* handle) {
    return Guarded(-1, [&] { return AsHandle(handle)->getNumPieces(); });
}

API int32_t DownloadHandleGetConnections(void* handle) {
    return Guarded(-1, [&] { return AsHandle(handle)->getConnections(); });
}

// Takes a GID because aria2's download handles don't give access to the peers.
API int32_t GetSeederCount(void* session, uint64_t gid) {
    return Guarded(-1, [&] { return CountSeeders(AsSession(session), gid); });
}

API int32_t DownloadHandleGetErrorCode(void* handle) {
    return Guarded(-1, [&] { return AsHandle(handle)->getErrorCode(); });
}

API int32_t DownloadHandleGetFollowedBy(void* handle, uint64_t** gidsOut) {
    return Guarded(-1, [&] {
        const auto& gids = AsHandle(handle)->getFollowedBy();
        if (gidsOut) *gidsOut = CopyGids(gids);
        return static_cast<int32_t>(gids.size());
    });
}

API uint64_t DownloadHandleGetFollowing(void* handle) {
    return Guarded<uint64_t>(0, [&] { return AsHandle(handle)->getFollowing(); });
}

API uint64_t DownloadHandleGetBelongsTo(void* handle) {
    return Guarded<uint64_t>(0, [&] { return AsHandle(handle)->getBelongsTo(); });
}

API char* DownloadHandleGetDir(void* handle) {
    return Guarded<char*>(nullptr, [&] { return CopyString(AsHandle(handle)->getDir()); });
}

API int32_t DownloadHandleGetNumFiles(void* handle) {
    return Guarded(-1, [&] { return AsHandle(handle)->getNumFiles(); });
}

// index is 1-based. fileOut is left zeroed on failure.
API void DownloadHandleGetFile(void* handle, int32_t index, NativeFileData* fileOut) {
    if (!fileOut) return;
    *fileOut = {};
    Guarded(0, [&] {
        CopyFileData(AsHandle(handle)->getFile(index), *fileOut);
        return 0;
    });
}

API int32_t DownloadHandleGetFiles(void* handle, NativeFileData** filesOut) {
    return Guarded(-1, [&] {
        auto files = AsHandle(handle)->getFiles();
        if (filesOut) {
            auto* copies = AllocArray<NativeFileData>(files.size());
            try {
                for (size_t i = 0; i < files.size(); ++i) CopyFileData(files[i], copies[i]);
            } catch (...) {
                FreeFileDatas(copies, files.size());
                throw;
            }
            *filesOut = copies;
        }
        return static_cast<int32_t>(files.size());
    });
}

// infoOut is left zeroed on failure.
API void DownloadHandleGetBtMetaInfo(void* handle, NativeBtMetaInfoData* infoOut) {
    if (!infoOut) return;
    *infoOut = {};
    Guarded(0, [&] {
        CopyBtMetaInfo(AsHandle(handle)->getBtMetaInfo(), *infoOut);
        return 0;
    });
}

API char* DownloadHandleGetOption(void* handle, const char* name) {
    return Guarded<char*>(nullptr, [&] { return CopyString(AsHandle(handle)->getOption(OrEmpty(name))); });
}

API int32_t DownloadHandleGetOptions(void* handle, NativeKeyVal** optionsOut) {
    return Guarded(-1, [&] {
        auto kv = AsHandle(handle)->getOptions();
        if (optionsOut) *optionsOut = CopyKeyVals(kv);
        return static_cast<int32_t>(kv.size());
    });
}

// ---- Releasing memory handed to the caller ----

API void FreeString(char* s) {
    std::free(s);
}

API void FreeGidArray(uint64_t* gids) {
    std::free(gids);
}

API void FreeKeyValArray(NativeKeyVal* options, int32_t count) {
    FreeKeyVals(options, static_cast<size_t>(count));
}

// Releases the fields of a single NativeFileData from DownloadHandleGetFile; the struct itself is the caller's.
API void FreeFileData(NativeFileData* file) {
    if (file) FreeFileDataFields(*file);
}

API void FreeFileDataArray(NativeFileData* files, int32_t count) {
    FreeFileDatas(files, static_cast<size_t>(count));
}

// Releases the fields of a NativeBtMetaInfoData from DownloadHandleGetBtMetaInfo; the struct itself is the caller's.
API void FreeBtMetaInfoData(NativeBtMetaInfoData* info) {
    if (info) FreeBtMetaInfoFields(*info);
}
