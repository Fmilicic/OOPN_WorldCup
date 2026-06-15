using WorldCup.Data.Enums;
using WorldCup.Data.Models;
namespace WorldCup.Data.DataSources;

public interface IWorldCupDataSource
{
    Task<IReadOnlyList<TeamResult>> GetTeamsAsync(Championship championship, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Match>> GetMatchesAsync(Championship championship, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Match>> GetMatchesByCountryAsync(Championship championship, string fifaCode, CancellationToken cancellationToken = default);
}
