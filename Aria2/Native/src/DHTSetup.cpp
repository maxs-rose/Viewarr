// Compiles aria2's DHTSetup.cc, which build.zig leaves out, with support for several DHT entry points.
//
// aria2 can bootstrap from a list of nodes, but its dht-entry-point options only take one host. They are
// parsed as a URL though, ignoring any path, so further nodes can be passed as "host:port/host:port/...".

#include "DHTEntryPointNameResolveCommand.h"

#include <cstdlib>
#include <string>
#include <utility>
#include <vector>

#include "DownloadEngine.h"
#include "Option.h"
#include "SocketCore.h"
#include "prefs.h"

namespace aria2
{
    // Used by DHTSetup.cc in place of its base class.
    class MultiEntryPointCommand : public DHTEntryPointNameResolveCommand
    {
        using EntryPoints = std::vector<std::pair<std::string, uint16_t>>;

        static EntryPoints Parse(const std::string& nodes)
        {
            EntryPoints entryPoints;
            for (size_t start = 0; start < nodes.size();)
            {
                auto end = nodes.find('/', start);
                if (end == std::string::npos) end = nodes.size();

                const auto node = nodes.substr(start, end - start);
                const auto colon = node.rfind(':');
                if (colon != std::string::npos)
                    entryPoints.emplace_back(node.substr(0, colon),
                                             static_cast<uint16_t>(std::strtoul(node.c_str() + colon + 1, nullptr, 10)));
                start = end + 1;
            }
            return entryPoints;
        }

    public:
        // Reads every node from the option, rather than using the single one DHTSetup passes in.
        MultiEntryPointCommand(cuid_t cuid, DownloadEngine* e, int family, const EntryPoints&)
            : DHTEntryPointNameResolveCommand(
                cuid, e, family,
                Parse(e->getOption()->get(family == AF_INET ? PREF_DHT_ENTRY_POINT : PREF_DHT_ENTRY_POINT6)))
        {
        }
    };
} // namespace aria2

// The real class's header is already included above, so this only affects its use in DHTSetup.cc.
#define DHTEntryPointNameResolveCommand MultiEntryPointCommand
#include "DHTSetup.cc"
