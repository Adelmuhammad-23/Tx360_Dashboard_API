using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tx360_Dashboard_API.Strategies.Dtos;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;

namespace Tx360_Dashboard_API.Strategies;

public class StrategiesAppService : Tx360_Dashboard_APIAppService, IStrategyAppService
{
    private readonly IRepository<Strategy, int> _strategyRepository;

    public StrategiesAppService(IRepository<Strategy, int> strategyRepository)
    {
        _strategyRepository = strategyRepository;
    }

    public async Task<StrategyListResultDto> GetListAsync(StrategyListRequestDto input)
    {
        var queryable = await _strategyRepository.GetQueryableAsync();

        var query = queryable.AsQueryable();

        if (!string.IsNullOrWhiteSpace(input.Status) && !string.Equals(input.Status, "all", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(x => x.Status == input.Status);
        }

        var total = await AsyncExecuter.CountAsync(query);

        var strategies = await AsyncExecuter.ToListAsync(
            query.OrderByDescending(x => x.CreationTime)
                .PageBy(input.SkipCount, input.MaxResultCount)
        );

        var allStrategies = await _strategyRepository.GetListAsync();
        var statusCounts = new StrategyListMetaStatusCountsDto
        {
            All = allStrategies.Count,
            Draft = allStrategies.Count(x => string.Equals(x.Status, "draft", StringComparison.OrdinalIgnoreCase)),
            InProgress = allStrategies.Count(x => string.Equals(x.Status, "inProgress", StringComparison.OrdinalIgnoreCase)),
            Active = allStrategies.Count(x => string.Equals(x.Status, "active", StringComparison.OrdinalIgnoreCase)),
            Completed = allStrategies.Count(x => string.Equals(x.Status, "completed", StringComparison.OrdinalIgnoreCase))
        };

        var items = strategies.Select(MapToDto).ToList();

        var meta = new StrategyListMetaDto
        {
            Total = total,
            Page = input.Page,
            Limit = input.MaxResultCount,
            TotalPages = (int)Math.Ceiling(total / (double)input.MaxResultCount),
            StatusCounts = statusCounts
        };

        return new StrategyListResultDto
        {
            Data = items,
            Meta = meta
        };
    }

    public async Task<StrategyDto> GetAsync(int id)
    {
        var strategy = await _strategyRepository.FindAsync(id);
        if (strategy == null)
        {
            throw new StrategyNotFoundException(id);
        }
        return MapToDto(strategy);
    }

    public async Task<StrategyDto> CreateAsync(CreateStrategyDto input)
    {
        ValidateCreate(input);

        var strategy = new Strategy(
            input.Title.Trim(),
            input.ResponsibleName.Trim(),
            input.TimePeriod.From!.Value.Date,
            input.TimePeriod.To!.Value.Date,
            input.Description
        );

        strategy = await _strategyRepository.InsertAsync(strategy);

        return MapToDto(strategy);
    }

    public async Task<StrategyDto> UpdateAsync(int id, UpdateStrategyDto input)
    {
        var strategy = await _strategyRepository.FindAsync(id);
        if (strategy == null)
        {
            throw new StrategyNotFoundException(id);
        }

        ValidateUpdate(input);

        if (!string.IsNullOrWhiteSpace(input.Title))
        {
            strategy.UpdateTitle(input.Title.Trim());
        }

        if (input.Description != null)
        {
            strategy.UpdateDescription(input.Description);
        }

        if (!string.IsNullOrWhiteSpace(input.ResponsibleName))
        {
            strategy.UpdateResponsibleName(input.ResponsibleName.Trim());
        }

        if (input.TimePeriod != null)
        {
            var from = input.TimePeriod.From ?? strategy.TimePeriodFrom;
            var to = input.TimePeriod.To ?? strategy.TimePeriodTo;
            strategy.UpdateTimePeriod(from.Date, to.Date);
        }

        if (!string.IsNullOrWhiteSpace(input.Status))
        {
            strategy.UpdateStatus(input.Status.Trim());
        }

        strategy = await _strategyRepository.UpdateAsync(strategy);

        return MapToDto(strategy);
    }

    public async Task DeleteAsync(int id)
    {
        var strategy = await _strategyRepository.FindAsync(id);
        if (strategy == null)
        {
            throw new StrategyNotFoundException(id);
        }
        await _strategyRepository.DeleteAsync(strategy);
    }

    public async Task<StrategyDto> DuplicateAsync(int id)
    {
        var original = await _strategyRepository.FindAsync(id);
        if (original == null)
        {
            throw new StrategyNotFoundException(id);
        }

        var copy = new Strategy(
            original.Title + " (نسخة)",
            original.ResponsibleName,
            original.TimePeriodFrom,
            original.TimePeriodTo,
            original.Description
        );

        copy.UpdateProgress(0);
        copy.UpdateStatus("draft");

        copy = await _strategyRepository.InsertAsync(copy);

        return MapToDto(copy);
    }

    private static StrategyDto MapToDto(Strategy strategy)
    {
        return new StrategyDto
        {
            Id = strategy.Id,
            Title = strategy.Title,
            Description = strategy.Description,
            Consultant = new ConsultantDto
            {
                Id = strategy.Id,
                Name = strategy.ResponsibleName,
                Role = "Consultant"
            },
            TimePeriod = new TimePeriodDto
            {
                From = strategy.TimePeriodFrom,
                To = strategy.TimePeriodTo
            },
            Progress = strategy.Progress,
            Status = strategy.Status,
            CreatedAt = strategy.CreationTime,
            UpdatedAt = strategy.LastModificationTime ?? strategy.CreationTime
        };
    }

    private static void ValidateCreate(CreateStrategyDto input)
    {
        if (string.IsNullOrWhiteSpace(input.Title) || input.Title.Trim().Length < 3)
        {
            throw new StrategyValidationException("title", "Title is required and must be at least 3 characters");
        }

        if (string.IsNullOrWhiteSpace(input.ResponsibleName) || input.ResponsibleName.Trim().Length < 2)
        {
            throw new StrategyValidationException("responsibleName", "Responsible name is required and must be at least 2 characters");
        }

        if (input.TimePeriod == null || !input.TimePeriod.From.HasValue || !input.TimePeriod.To.HasValue)
        {
            throw new StrategyValidationException("timePeriod", "Time period is required");
        }

        if (input.TimePeriod.To < input.TimePeriod.From)
        {
            throw new InvalidTimePeriodException();
        }
    }

    private static void ValidateUpdate(UpdateStrategyDto input)
    {
        if (!string.IsNullOrWhiteSpace(input.Title) && input.Title.Trim().Length < 3)
        {
            throw new StrategyValidationException("title", "Title must be at least 3 characters");
        }

        if (!string.IsNullOrWhiteSpace(input.ResponsibleName) && input.ResponsibleName.Trim().Length < 2)
        {
            throw new StrategyValidationException("responsibleName", "Responsible name must be at least 2 characters");
        }

        if (input.TimePeriod != null &&
            input.TimePeriod.From.HasValue &&
            input.TimePeriod.To.HasValue &&
            input.TimePeriod.To < input.TimePeriod.From)
        {
            throw new InvalidTimePeriodException();
        }

        if (!string.IsNullOrWhiteSpace(input.Status) && !IsValidStatus(input.Status))
        {
            throw new InvalidStatusException();
        }
    }

    private static bool IsValidStatus(string status)
    {
        return status is "draft" or "inProgress" or "active" or "completed";
    }
}

public class StrategyNotFoundException : BusinessException
{
    public StrategyNotFoundException(int id)
        : base("STRATEGY_NOT_FOUND", $"Strategy with ID {id} was not found.")
    {
        WithData("Id", id);
    }
}

public class StrategyValidationException : BusinessException
{
    public string Field { get; }

    public StrategyValidationException(string field, string message)
        : base("STRATEGY_VALIDATION_ERROR", message)
    {
        Field = field;
        WithData("Field", field);
    }
}

public class InvalidTimePeriodException : BusinessException
{
    public InvalidTimePeriodException()
        : base("STRATEGY_INVALID_TIME_PERIOD", "The end date must be greater than or equal to the start date.")
    {
    }
}

public class InvalidStatusException : BusinessException
{
    public InvalidStatusException()
        : base("STRATEGY_INVALID_STATUS", "Status must be one of: draft, inProgress, active, or completed.")
    {
    }
}
