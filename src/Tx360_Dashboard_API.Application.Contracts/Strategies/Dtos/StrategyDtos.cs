using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace Tx360_Dashboard_API.Strategies.Dtos;

public class StrategyDto : EntityDto<int>
{
    public string Title { get; set; } = default!;

    public string? Description { get; set; }

    public ConsultantDto Consultant { get; set; } = default!;

    public TimePeriodDto TimePeriod { get; set; } = default!;

    public int Progress { get; set; }

    public string Status { get; set; } = default!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}

public class ConsultantDto
{
    public int Id { get; set; }

    public string Name { get; set; } = default!;

    public string Role { get; set; } = default!;
}

public class TimePeriodDto
{
    public DateTime From { get; set; }

    public DateTime To { get; set; }
}

public class CreateStrategyDto
{
    public string Title { get; set; } = default!;

    public string ResponsibleName { get; set; } = default!;

    public TimePeriodInputDto TimePeriod { get; set; } = default!;

    public string? Description { get; set; }
}

public class UpdateStrategyDto
{
    public string? Title { get; set; }

    public string? ResponsibleName { get; set; }

    public TimePeriodInputDto? TimePeriod { get; set; }

    public string? Description { get; set; }

    public string? Status { get; set; }
}

public class TimePeriodInputDto
{
    public DateTime? From { get; set; }

    public DateTime? To { get; set; }
}

public class StrategyListRequestDto : PagedResultRequestDto
{
    /// <summary>
    /// Filter by status: all, draft, inProgress, active, completed
    /// </summary>
    public string Status { get; set; } = "all";

    /// <summary>
    /// Page number (1-based)
    /// </summary>
    public int Page { get; set; } = 1;
}

public class StrategyListMetaStatusCountsDto
{
    public int All { get; set; }
    public int Draft { get; set; }
    public int InProgress { get; set; }
    public int Active { get; set; }
    public int Completed { get; set; }
}

public class StrategyListMetaDto
{
    public int Total { get; set; }

    public int Page { get; set; }

    public int Limit { get; set; }

    public int TotalPages { get; set; }

    public StrategyListMetaStatusCountsDto StatusCounts { get; set; } = default!;
}

public class StrategyListResultDto
{
    public IReadOnlyList<StrategyDto> Data { get; set; } = Array.Empty<StrategyDto>();

    public StrategyListMetaDto Meta { get; set; } = default!;
}






