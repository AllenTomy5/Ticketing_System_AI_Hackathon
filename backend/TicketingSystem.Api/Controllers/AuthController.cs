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

    /// <summary>Verifies an account using the emailed token. Single-use, 24h expiry.</summary>
    [HttpGet("verify-email")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> VerifyEmail([FromQuery] string token, CancellationToken ct)
    {
        var result = await _authService.VerifyEmailAsync(token, ct);

        return result == VerifyEmailResult.Success
            ? Ok(new { message = "Email verified. You can now log in." })
            : BadRequest(new { message = "This verification link is invalid or has expired." });
    }

    /// <summary>
    /// Re-sends a verification email, invalidating any previous tokens. Always returns 200
    /// (even for unknown/verified emails) to avoid revealing which emails are registered.
    /// </summary>
    [HttpPost("resend-verification")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ResendVerification([FromBody] ResendVerificationRequest request, CancellationToken ct)
    {
        await _authService.ResendVerificationAsync(request.Email, ct);
        return Ok(new { message = "If that account exists and is unverified, a new verification email has been sent." });
    }
}
