using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaukriClone.Api.DTOs;
using NaukriClone.Api.Extensions;
using NaukriClone.Api.Services;

namespace NaukriClone.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth) => _auth = auth;

    [HttpPost("register")]
    public async Task<ActionResult<RegisterResponse>> Register(RegisterRequest req) =>
        Ok(await _auth.RegisterAsync(req));

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest req) =>
        Ok(await _auth.LoginAsync(req));

    [HttpPost("login/otp/send")]
    public async Task<ActionResult<MessageResponse>> SendOtp(OtpSendRequest req) =>
        Ok(await _auth.SendOtpAsync(req));

    [HttpPost("login/otp/verify")]
    public async Task<ActionResult<LoginResponse>> VerifyOtp(OtpVerifyRequest req) =>
        Ok(await _auth.VerifyOtpAsync(req));

    [HttpPost("google")]
    public async Task<ActionResult<LoginResponse>> GoogleLogin(GoogleLoginRequest req) =>
        Ok(await _auth.GoogleLoginAsync(req));

    [HttpPost("forgot-password")]
    public async Task<ActionResult<MessageResponse>> ForgotPassword(ForgotPasswordRequest req) =>
        Ok(await _auth.ForgotPasswordAsync(req));

    [HttpPost("reset-password")]
    public async Task<ActionResult<MessageResponse>> ResetPassword(ResetPasswordRequest req) =>
        Ok(await _auth.ResetPasswordAsync(req));

    [Authorize]
    [HttpPost("logout")]
    public async Task<ActionResult<MessageResponse>> Logout() =>
        Ok(await _auth.LogoutAsync(User.GetUserId()));
}
