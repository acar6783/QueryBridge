using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QueryBridge.Models;
using QueryBridge.Services;

namespace QueryBridge.Controllers;

[ApiController]
[Authorize]
[Route("api/query")]
public sealed class QueryController : ControllerBase
{
    private readonly QueryExecutionService _queryExecutionService;
    private readonly ILogger<QueryController> _logger;

    public QueryController(QueryExecutionService queryExecutionService, ILogger<QueryController> logger)
    {
        _queryExecutionService = queryExecutionService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<List<object>>>> QueryAsync([FromBody] SqlRequest request, CancellationToken cancellationToken)
    {
        var response = new ApiResponse<List<object>>();

        if (!ModelState.IsValid)
        {
            response.Errors.AddRange(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return BadRequest(response);
        }

        try
        {
            var login = new LoginRequest
            {
                Username = request.Username,
                Password = request.Password
            };
            response.Result = await _queryExecutionService.QueryAsync(login, request.Sql, cancellationToken);
            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            response.Errors.Add(ex.Message);
            return BadRequest(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Query execution failed.");
            response.Errors.Add(ex.Message);
            return BadRequest(response);
        }
    }

    [HttpPost("execute")]
    public async Task<ActionResult<ApiResponse<int>>> ExecuteAsync([FromBody] SqlRequest request, CancellationToken cancellationToken)
    {
        var response = new ApiResponse<int>();

        if (!ModelState.IsValid)
        {
            response.Errors.AddRange(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return BadRequest(response);
        }

        try
        {
            var login = new LoginRequest
            {
                Username = request.Username,
                Password = request.Password
            };
            response.Result = await _queryExecutionService.ExecuteAsync(login, request.Sql, cancellationToken);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Execute failed.");
            response.Errors.Add(ex.Message);
            return BadRequest(response);
        }
    }
}