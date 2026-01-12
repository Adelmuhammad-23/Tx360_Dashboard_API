using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace Tx360_Dashboard_API.Strategies;

public class Strategy : AuditedAggregateRoot<int>
{
    public string Title { get; set; } = default!;

    public string? Description { get; set; }

    public string ResponsibleName { get; set; } = default!;

    public DateTime TimePeriodFrom { get; set; }

    public DateTime TimePeriodTo { get; set; }

    public int Progress { get; set; }

    public string Status { get; set; } = default!;

    protected Strategy()
    {
        // For ORM
    }

    public Strategy(
        string title,
        string responsibleName,
        DateTime timePeriodFrom,
        DateTime timePeriodTo,
        string? description = null)
    {
        Title = title;
        ResponsibleName = responsibleName;
        TimePeriodFrom = timePeriodFrom;
        TimePeriodTo = timePeriodTo;
        Description = description;
        Progress = 0;
        Status = "draft";
    }

    public void UpdateTitle(string title)
    {
        Title = title;
    }

    public void UpdateDescription(string? description)
    {
        Description = description;
    }

    public void UpdateResponsibleName(string responsibleName)
    {
        ResponsibleName = responsibleName;
    }

    public void UpdateTimePeriod(DateTime from, DateTime to)
    {
        if (to < from)
        {
            throw new InvalidOperationException("TimePeriod.to must be greater than or equal to timePeriod.from");
        }

        TimePeriodFrom = from;
        TimePeriodTo = to;
    }

    public void UpdateStatus(string status)
    {
        if (!IsValidStatus(status))
        {
            throw new InvalidOperationException("Status must be one of: draft, inProgress, active, completed");
        }

        Status = status;
    }

    public void UpdateProgress(int progress)
    {
        if (progress < 0 || progress > 100)
        {
            throw new InvalidOperationException("Progress must be between 0 and 100");
        }

        Progress = progress;
    }

    private static bool IsValidStatus(string status)
    {
        return status is "draft" or "inProgress" or "active" or "completed";
    }
}






