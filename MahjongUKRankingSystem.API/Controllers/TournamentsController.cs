using MahjongUKRankingSystem.Logic.Commands;
using MahjongUKRankingSystem.Logic.Models;
using Microsoft.AspNetCore.Mvc;

namespace MahjongUKRankingSystem.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class RankingsController : ControllerBase
    {
        [HttpGet]
        [Route("GetLatestData")]
        public async Task<GetLatestRankingsDataDto> GetLatestData(
            [FromServices] GetLatestRankingsDataCommand command,
            [FromQuery] DateTime? notBefore,
            [FromQuery] string? country,
            CancellationToken cancellationToken)
        {
            var requestDto = new GetLatestRankingsDataRequestDto(
                notBefore.HasValue
                    ? DateOnly.FromDateTime(notBefore.Value)
                    : DateOnly.FromDateTime(DateTime.UtcNow),
                country ?? "gb");
            
            return await command.ExecuteAsync(requestDto, cancellationToken);
        }
    }
}
