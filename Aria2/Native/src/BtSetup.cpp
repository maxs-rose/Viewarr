// Compiles aria2's BtSetup.cc, which build.zig leaves out, connecting to peers faster.
//
// aria2 only starts 5 connections every 10 seconds, so it takes minutes to make use of a large swarm.

#include "ActivePeerConnectionCommand.h"

#include <algorithm>
#include <chrono>
#include <memory>

#include "BtRuntime.h"

namespace aria2
{
    // Used by BtSetup.cc in place of its base class.
    class FastPeerConnectionCommand : public ActivePeerConnectionCommand
    {
        static constexpr std::chrono::seconds INTERVAL{2};
        static constexpr int CONNECTIONS_PER_INTERVAL = 30;

        std::shared_ptr<BtRuntime> runtime;

    public:
        FastPeerConnectionCommand(cuid_t cuid, RequestGroup* requestGroup, DownloadEngine* e, std::chrono::seconds)
            : ActivePeerConnectionCommand(cuid, requestGroup, e, INTERVAL)
        {
        }

        // Hides the base class's method, to get at the runtime it keeps private.
        void setBtRuntime(const std::shared_ptr<BtRuntime>& btRuntime)
        {
            runtime = btRuntime;
            ActivePeerConnectionCommand::setBtRuntime(btRuntime);
        }

        bool execute() override
        {
            // aria2 doesn't apply bt-max-peers to the connections it starts while downloading. 0 means no limit.
            const int maxPeers = runtime->getMaxPeers();
            setNumNewConnection(maxPeers == 0
                                    ? CONNECTIONS_PER_INTERVAL
                                    : std::clamp(maxPeers - runtime->getConnections(), 0, CONNECTIONS_PER_INTERVAL));
            return ActivePeerConnectionCommand::execute();
        }
    };
} // namespace aria2

// The real class's header is already included above, so this only affects its use in BtSetup.cc.
#define ActivePeerConnectionCommand FastPeerConnectionCommand
#include "BtSetup.cc"
