using System.Threading.Tasks;
using Tx360_Dashboard_API.Strategies.Dtos;
using Volo.Abp.Application.Services;

namespace Tx360_Dashboard_API.Strategies;

public interface IStrategyAppService : IApplicationService
{
    Task<StrategyListResultDto> GetListAsync(StrategyListRequestDto input);

    Task<StrategyDto> GetAsync(int id);

    Task<StrategyDto> CreateAsync(CreateStrategyDto input);

    Task<StrategyDto> UpdateAsync(int id, UpdateStrategyDto input);

    Task DeleteAsync(int id);

    Task<StrategyDto> DuplicateAsync(int id);
}







