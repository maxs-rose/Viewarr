// Counts the seeders of a torrent, which aria2 only offers over RPC (as numSeeders) and not in its public API.

#include "aria2api.h"

#include <cstdint>

#include "BtRegistry.h"
#include "Context.h"
#include "DownloadEngine.h"
#include "MultiUrlRequestInfo.h"
#include "Peer.h"
#include "PeerStorage.h"

// Exported by aria2.cpp, which owns the session handle. Returns 0 if the download isn't a running torrent.
int32_t CountSeeders(aria2::Session* session, aria2::A2Gid gid)
{
    const auto& engine = session->context->reqinfo->getDownloadEngine();
    const auto& torrent = engine->getBtRegistry()->get(gid);
    if (!torrent || !torrent->peerStorage) return 0;

    const auto& peers = torrent->peerStorage->getUsedPeers();
    return static_cast<int32_t>(aria2::countSeeder(peers.begin(), peers.end()));
}
