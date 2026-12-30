using Refit;

namespace Viewarr.Modules.Discover.Clients.Models.Tmdb;

public union DetailResponse(IApiResponse<TvDetails>, IApiResponse<MovieDetails>);