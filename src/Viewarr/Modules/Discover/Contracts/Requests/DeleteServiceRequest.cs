using FastEndpoints;

namespace Viewarr.Modules.Discover.Contracts.Requests;

public sealed record DeleteServiceRequest([property: RouteParam] int Id);
