// Replaces aria2's own Logger.cc, which build.zig leaves out, because aria2 can otherwise only log to a
// file or the console. This implements the same class (declared in aria2's Logger.h), sending messages to
// a callback instead. The file and console members do nothing; they exist because aria2's LogFactory uses them.

#include "Logger.h"

#include <cstdint>

#include "Exception.h"

#ifdef _WIN32
#define API extern "C" __declspec(dllexport)
#else
#define API extern "C" __attribute__((visibility("default")))
#endif

namespace
{
    // All strings are UTF-8 and only valid during the call. trace is empty unless an exception was logged.
    using NativeLogCallback = void (*)(int32_t level, const char* sourceFile, int32_t line, const char* message,
                                       const char* trace, void* userData);

    // aria2's logger is a process-wide singleton, but it logs on the thread that runs the session. Keeping the
    // callback per thread gives each session its own.
    thread_local NativeLogCallback logCallback = nullptr;
    thread_local void* logUserData = nullptr;

    // __FILE__ is a full path into zig's package cache.
    const char* FileName(const char* path)
    {
        const char* name = path;
        for (const char* c = path; *c; ++c)
            if (*c == '/' || *c == '\\') name = c + 1;
        return name;
    }
} // namespace

// Sets the callback for messages logged on the calling thread, or removes it if callback is nullptr.
API void SetLogCallback(NativeLogCallback callback, void* userData)
{
    logCallback = callback;
    logUserData = userData;
}

namespace aria2
{
    // The C# NativeLogLevel enum has the same values.
    static_assert(Logger::A2_DEBUG == 1 && Logger::A2_INFO == 2 && Logger::A2_NOTICE == 4 && Logger::A2_WARN == 8 &&
        Logger::A2_ERROR == 16);

    Logger::Logger() : logLevel_(A2_DEBUG), consoleLogLevel_(A2_NOTICE), consoleOutput_(false), colorOutput_(false)
    {
    }

    Logger::~Logger() = default;

    void Logger::openFile(const std::string&)
    {
    }

    void Logger::closeFile()
    {
    }

    void Logger::setConsoleOutput(bool enabled) { consoleOutput_ = enabled; }

    void Logger::setColorOutput(bool enabled) { colorOutput_ = enabled; }

    bool Logger::fileLogEnabled(LEVEL) { return false; }

    bool Logger::consoleLogEnabled(LEVEL) { return false; }

    bool Logger::levelEnabled(LEVEL level) { return level >= logLevel_ && logCallback; }

    void Logger::writeLog(LEVEL level, const char* sourceFile, int lineNum, const char* msg, const char* trace)
    {
        if (logCallback && level >= logLevel_) logCallback(level, FileName(sourceFile), lineNum, msg, trace, logUserData);
    }

    void Logger::log(LEVEL level, const char* sourceFile, int lineNum, const char* msg)
    {
        writeLog(level, sourceFile, lineNum, msg, "");
    }

    void Logger::log(LEVEL level, const char* sourceFile, int lineNum, const std::string& msg)
    {
        writeLog(level, sourceFile, lineNum, msg.c_str(), "");
    }

    void Logger::log(LEVEL level, const char* sourceFile, int lineNum, const char* msg, const Exception& ex)
    {
        writeLog(level, sourceFile, lineNum, msg, ex.stackTrace().c_str());
    }

    void Logger::log(LEVEL level, const char* sourceFile, int lineNum, const std::string& msg, const Exception& ex)
    {
        writeLog(level, sourceFile, lineNum, msg.c_str(), ex.stackTrace().c_str());
    }
} // namespace aria2
