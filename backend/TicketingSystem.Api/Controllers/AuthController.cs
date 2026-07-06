using Microsoft.AspNetCore.Mvc;
using TicketingSystem.Api.DTOs.Auth;
using TicketingSystem.Api.Services;

namespace TicketingSystem.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>Registers a new (unverified) user.</summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        var result = await _authService.RegisterAsync(request.Email, request.Password, ct);

        if (!result.Succeeded)
        {
            return Conflict(new { message = "A user with this email already exists." });
        }

        var response = UserResponse.FromEntity(result.User!);
        return CreatedAtAction(nameof(Register), new { id = response.Id }, response);
    }
}
