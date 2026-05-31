using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using QueryBridge.Models;
using QueryBridge.Services;

namespace QueryBridge.Controllers;

[ApiController]
[Route("api/authentication")]
public sealed class AuthenticationController : ControllerBase
{
    private readonly AppAuthOptions _appAuthOptions;
    private readonly JwtTokenService _jwtTokenService;
    private readonly ILogger<AuthenticationController> _logger;

    public AuthenticationController(IOptions<AppAuthOptions> appAuthOptions, JwtTokenService jwtTokenService, ILogger<AuthenticationController> logger)
    {
        _appAuthOptions = appAuthOptions.Value;
        _jwtTokenService = jwtTokenService;
        _logger = logger;
    }

    [HttpPost("login")]
    public ActionResult<ApiResponse<string>> Login([FromBody] LoginRequest request)
    {
        var response = new ApiResponse<string>();

        if (!ModelState.IsValid)
        {
            response.Errors.AddRange(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return BadRequest(response);
        }

        if (!string.Equals(request.Username, _appAuthOptions.Username, StringComparison.Ordinal) ||
            !string.Equals(request.Password, _appAuthOptions.Password, StringComparison.Ordinal))
        {
            _logger.LogWarning("Login failed for user {Username}", request.Username);
            response.Errors.Add("Invalid username or password.");
            return Unauthorized(response);
        }

        try
        {
            response.Result = _jwtTokenService.CreateToken(request);
            _logger.LogInformation("Login succeeded for user {Username}", request.Username);
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Login request rejected due to invalid runtime configuration.");
            response.Errors.Add("The login request could not be processed because the service configuration is invalid.");
            return BadRequest(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Login failed due to an unexpected error for user {Username}", request.Username);
            response.Errors.Add("An unexpected error occurred while generating the authentication token.");
            return StatusCode(StatusCodes.Status500InternalServerError, response);
        }
    }
}