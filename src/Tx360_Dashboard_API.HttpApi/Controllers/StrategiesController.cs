using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tx360_Dashboard_API.Controllers;
using Tx360_Dashboard_API.Strategies;
using Tx360_Dashboard_API.Strategies.Dtos;
using Volo.Abp;

namespace Tx360_Dashboard_API.HttpApi.Controllers;

[Route("api/strategies")]
[AllowAnonymous]

public class StrategiesController : Tx360_Dashboard_APIController
{
    private readonly IStrategyAppService _strategyAppService;

    public StrategiesController(IStrategyAppService strategyAppService)
    {
        _strategyAppService = strategyAppService;
    }

    [HttpGet()]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.OK)]
    public async Task<IActionResult> GetListAsync([FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int limit = 10)
    {

        var input = new StrategyListRequestDto
        {
            Status = string.IsNullOrWhiteSpace(status) ? "all" : status!,
            Page = page,
            SkipCount = (page - 1) * limit,
            MaxResultCount = limit
        };

        var result = await _strategyAppService.GetListAsync(input);

        return Ok(new
        {
            data = result.Data,
            meta = result.Meta
        });
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.NotFound)]
    public async Task<IActionResult> GetAsync(int id)
    {
        try
        {
            var strategy = await _strategyAppService.GetAsync(id);
            return Ok(new { data = strategy });
        }
        catch (BusinessException ex) when (ex.Code == "STRATEGY_NOT_FOUND")
        {
            return NotFound(new
            {
                error = new
                {
                    code = "NOT_FOUND",
                    message = ex.Message ?? $"Strategy with ID {id} not found"
                }
            });
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> CreateAsync([FromBody] CreateStrategyRequestBody body)
    {
        try
        {
            var input = new CreateStrategyDto
            {
                Title = body.Title,
                ResponsibleName = body.ResponsibleName,
                Description = body.Description,
                TimePeriod = body.TimePeriod == null
                    ? null!
                    : new TimePeriodInputDto
                    {
                        From = ParseDate(body.TimePeriod.From),
                        To = ParseDate(body.TimePeriod.To)
                    }
            };

            var strategy = await _strategyAppService.CreateAsync(input);

            return StatusCode((int)HttpStatusCode.Created, new { data = strategy });
        }
        catch (BusinessException ex)
        {
            if (ex.Code == "STRATEGY_VALIDATION_ERROR")
            {
                return BadRequest(new
                {
                    error = new
                    {
                        code = "VALIDATION_ERROR",
                        message = "Validation failed",
                        details = BuildValidationDetails(ex)
                    }
                });
            }

            if (ex.Code == "STRATEGY_INVALID_TIME_PERIOD")
            {
                return BadRequest(new
                {
                    error = new
                    {
                        code = "VALIDATION_ERROR",
                        message = "Validation failed",
                        details = new
                        {
                            timePeriod = new[] { ex.Message }
                        }
                    }
                });
            }

            throw;
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.NotFound)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] UpdateStrategyRequestBody body)
    {
        try
        {
            var input = new UpdateStrategyDto
            {
                Title = body.Title,
                ResponsibleName = body.ResponsibleName,
                Description = body.Description,
                Status = body.Status,
                TimePeriod = body.TimePeriod == null
                    ? null
                    : new TimePeriodInputDto
                    {
                        From = body.TimePeriod.From != null ? ParseDate(body.TimePeriod.From) : null,
                        To = body.TimePeriod.To != null ? ParseDate(body.TimePeriod.To) : null
                    }
            };

            var strategy = await _strategyAppService.UpdateAsync(id, input);

            return Ok(new { data = strategy });
        }
        catch (BusinessException ex) when (ex.Code == "STRATEGY_NOT_FOUND")
        {
            return NotFound(new
            {
                error = new
                {
                    code = "NOT_FOUND",
                    message = ex.Message ?? $"Strategy with ID {id} not found"
                }
            });
        }
        catch (BusinessException ex)
        {
            if (ex.Code == "STRATEGY_VALIDATION_ERROR")
            {
                return BadRequest(new
                {
                    error = new
                    {
                        code = "VALIDATION_ERROR",
                        message = "Validation failed",
                        details = BuildValidationDetails(ex)
                    }
                });
            }

            if (ex.Code == "STRATEGY_INVALID_TIME_PERIOD")
            {
                return BadRequest(new
                {
                    error = new
                    {
                        code = "VALIDATION_ERROR",
                        message = "Validation failed",
                        details = new
                        {
                            timePeriod = new[] { ex.Message }
                        }
                    }
                });
            }

            if (ex.Code == "STRATEGY_INVALID_STATUS")
            {
                return BadRequest(new
                {
                    error = new
                    {
                        code = "VALIDATION_ERROR",
                        message = "Validation failed",
                        details = new
                        {
                            status = new[] { ex.Message }
                        }
                    }
                });
            }

            throw;
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.NotFound)]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        try
        {
            await _strategyAppService.DeleteAsync(id);
            return Ok(new
            {
                success = true,
                message = "Strategy deleted successfully"
            });
        }
        catch (BusinessException ex) when (ex.Code == "STRATEGY_NOT_FOUND")
        {
            return NotFound(new
            {
                error = new
                {
                    code = "NOT_FOUND",
                    message = ex.Message ?? $"Strategy with ID {id} not found"
                }
            });
        }
    }

    [HttpPost("{id:int}/duplicate")]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(object), (int)HttpStatusCode.NotFound)]
    public async Task<IActionResult> DuplicateAsync(int id)
    {
        try
        {
            var strategy = await _strategyAppService.DuplicateAsync(id);
            return StatusCode((int)HttpStatusCode.Created, new { data = strategy });
        }
        catch (BusinessException ex) when (ex.Code == "STRATEGY_NOT_FOUND")
        {
            return NotFound(new
            {
                error = new
                {
                    code = "NOT_FOUND",
                    message = ex.Message ?? $"Strategy with ID {id} not found"
                }
            });
        }
    }

    private static DateTime? ParseDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        if (DateTime.TryParse(value, out var parsed))
        {
            return parsed;
        }

        var ex = new BusinessException("STRATEGY_VALIDATION_ERROR", "Time period dates must be valid ISO 8601 dates");
        ex.WithData("Field", "timePeriod");
        throw ex;
    }

    private static object BuildValidationDetails(BusinessException ex)
    {
        var dict = new Dictionary<string, string[]>();

        string? field = null;
        if (ex.Data is IDictionary dataDict && dataDict.Contains("Field"))
        {
            field = dataDict["Field"]?.ToString();
        }

        if (string.Equals(field, "Title", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(field, "title", StringComparison.OrdinalIgnoreCase))
        {
            dict["title"] = new[] { ex.Message };
        }
        else if (string.Equals(field, "responsibleName", StringComparison.OrdinalIgnoreCase))
        {
            dict["responsibleName"] = new[] { ex.Message };
        }
        else if (string.Equals(field, "timePeriod", StringComparison.OrdinalIgnoreCase))
        {
            dict["timePeriod"] = new[] { ex.Message };
        }
        else if (!string.IsNullOrWhiteSpace(field))
        {
            dict[field] = new[] { ex.Message };
        }
        else
        {
            dict["general"] = new[] { ex.Message };
        }

        return dict;
    }
}

public class CreateStrategyRequestBody
{
    public string Title { get; set; } = default!;

    public string ResponsibleName { get; set; } = default!;

    public TimePeriodRequestBody TimePeriod { get; set; } = default!;

    public string? Description { get; set; }
}

public class UpdateStrategyRequestBody
{
    public string? Title { get; set; }

    public string? ResponsibleName { get; set; }

    public TimePeriodRequestBody? TimePeriod { get; set; }

    public string? Description { get; set; }

    public string? Status { get; set; }
}

public class TimePeriodRequestBody
{
    public string From { get; set; } = default!;

    public string To { get; set; } = default!;
}


