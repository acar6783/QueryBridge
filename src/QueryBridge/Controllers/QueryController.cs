using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QueryBridge.Models;
using QueryBridge.Services;
using System.Data.Common;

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
            var login = CreateLoginRequest(request);
            response.Result = await _queryExecutionService.QueryAsync(login, request.Sql, cancellationToken);
            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            response.Errors.Add(ex.Message);
            return BadRequest(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Query request rejected due to invalid runtime configuration.");
            response.Errors.Add("The query request could not be processed because the service configuration is invalid.");
            return BadRequest(response);
        }
        catch (DbException ex)
        {
            _logger.LogError(ex, "Query execution failed while connecting to the database.");
            response.Errors.Add("The database request failed. Verify the selected database configuration and credentials.");
            return StatusCode(StatusCodes.Status502BadGateway, response);
        }
        catch (TimeoutException ex)
        {
            _logger.LogError(ex, "Query execution timed out.");
            response.Errors.Add("The database request timed out.");
            return StatusCode(StatusCodes.Status504GatewayTimeout, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Query execution failed.");
            response.Errors.Add("An unexpected error occurred while executing the query.");
            return StatusCode(StatusCodes.Status500InternalServerError, response);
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
            var login = CreateLoginRequest(request);
            response.Result = await _queryExecutionService.ExecuteAsync(login, request.Sql, cancellationToken);
            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            response.Errors.Add(ex.Message);
            return BadRequest(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Execute request rejected due to invalid runtime configuration.");
            response.Errors.Add("The execute request could not be processed because the service configuration is invalid.");
            return BadRequest(response);
        }
        catch (DbException ex)
        {
            _logger.LogError(ex, "Execute request failed while connecting to the database.");
            response.Errors.Add("The database request failed. Verify the selected database configuration and credentials.");
            return StatusCode(StatusCodes.Status502BadGateway, response);
        }
        catch (TimeoutException ex)
        {
            _logger.LogError(ex, "Execute request timed out.");
            response.Errors.Add("The database request timed out.");
            return StatusCode(StatusCodes.Status504GatewayTimeout, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Execute failed.");
            response.Errors.Add("An unexpected error occurred while executing the command.");
            return StatusCode(StatusCodes.Status500InternalServerError, response);
        }
    }

    private static LoginRequest CreateLoginRequest(SqlRequest request)
    {
        return new LoginRequest
        {
            Username = request.Username,
            Password = request.Password
        };
    }
}