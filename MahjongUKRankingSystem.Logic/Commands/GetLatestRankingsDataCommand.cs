using Microsoft.EntityFrameworkCore;
using MahjongUKRankingSystem.DbModels;
using MahjongUKRankingSystem.Logic.Models;
using Microsoft.Extensions.Logging;

namespace MahjongUKRankingSystem.Logic.Commands;

public class GetLatestRankingsDataCommand(
    MukrsContext dbContext,
    ILogger<GetLatestRankingsDataCommand> logger)
{
    private const string AllCountries = "all";

    public async Task<GetLatestRankingsDataDto> ExecuteAsync(
        GetLatestRankingsDataRequestDto requestDto,
        CancellationToken cancellationToken)
    {
        var notBefore = requestDto.NotBefore;
        var country = requestDto.Country;

        logger.LogInformation(
            "Retrieving rankings data not before {notBefore} for players from {country}",
            notBefore, country);

        var tournaments = await dbContext.Tournaments
            .Where(t => t.IsLatest)
            .Where(t => t.Date >= notBefore)
            .Select(t => new TournamentDto(
                t.Id,
                t.EmaId,
                t.Name,
                t.Place,
                t.Country,
                t.Date,
                t.Players,
                t.MersWeight,
                t.MukrsDays))
            .ToListAsync(cancellationToken);

        var tournamentIds = tournaments.Select(t => t.Id).ToList();

        var tournamentResults = await dbContext.TournamentResults
            .Where(tr => tournamentIds.Contains(tr.TournamentId))
            .Select(tr => new TournamentResultDto(
                tr.TournamentId,
                tr.PlayerId,
                tr.BaseRank))
            .ToListAsync(cancellationToken);

        var playerIds = tournamentResults.Select(tr => tr.PlayerId).Distinct().ToList();

        var playersQuery = dbContext.Players
            .Where(p => playerIds.Contains(p.Id));

        if (country != AllCountries)
        {
            playersQuery = playersQuery.Where(t => t.Country == country);
        }

        var players = await playersQuery
            .Select(p => new PlayerDto(
                p.Id,
                p.EmaNumber,
                p.FirstName,
                p.LastName,
                p.Country))
            .ToListAsync(cancellationToken);

        tournamentResults = tournamentResults
            .Where(tr => players.Any(p => p.Id == tr.PlayerId))
            .ToList();

        tournaments = tournaments
            .Where(t => tournamentResults.Any(tr => tr.TournamentId == t.Id))
            .ToList();

        return new GetLatestRankingsDataDto(
            tournaments,
            players,
            tournamentResults);
    }
}