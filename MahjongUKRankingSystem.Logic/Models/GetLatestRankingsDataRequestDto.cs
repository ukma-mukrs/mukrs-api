namespace MahjongUKRankingSystem.Logic.Models;

public record GetLatestRankingsDataRequestDto(
    DateOnly? NotBefore,
    string Country);