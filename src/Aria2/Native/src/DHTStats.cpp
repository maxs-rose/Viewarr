// Exports a count of the known DHT nodes, which aria2's public API doesn't offer.

#include "common.h"

#include <cstdint>
#include <memory>
#include <vector>

// DHTRegistry.h only declares the types it owns, but needs all of them to be complete.
#include "DHTBucket.h"
#include "DHTMessageDispatcher.h"
#include "DHTMessageFactory.h"
#include "DHTMessageReceiver.h"
#include "DHTNode.h"
#include "DHTPeerAnnounceStorage.h"
#include "DHTRegistry.h"
#include "DHTRoutingTable.h"
#include "DHTTaskFactory.h"
#include "DHTTaskQueue.h"
#include "DHTTokenTracker.h"

#ifdef _WIN32
#define API extern "C" __declspec(dllexport)
#else
#define API extern "C" __attribute__((visibility("default")))
#endif

namespace
{
    // Like other clients, this includes nodes that have merely been quiet for a while.
    int32_t CountNodes(const aria2::DHTRoutingTable* table)
    {
        if (!table) return 0;

        std::vector<std::shared_ptr<aria2::DHTBucket>> buckets;
        table->getBuckets(buckets);

        int32_t count = 0;
        for (const auto& bucket : buckets)
            for (const auto& node : bucket->getNodes())
                if (!node->isBad()) ++count;
        return count;
    }
}

// Returns 0, or -1 on failure. The counts are 0 until the first torrent starts the DHT.
API int32_t GetDhtNodeCount(int32_t* ipv4, int32_t* ipv6)
{
    if (!ipv4 || !ipv6) return -1;
    *ipv4 = *ipv6 = 0;

    try
    {
        using aria2::DHTRegistry;
        if (DHTRegistry::isInitialized()) *ipv4 = CountNodes(DHTRegistry::getData().routingTable.get());
        if (DHTRegistry::isInitialized6()) *ipv6 = CountNodes(DHTRegistry::getData6().routingTable.get());
        return 0;
    }
    catch (...)
    {
        return -1;
    }
}
