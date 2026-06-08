namespace NaukriClone.Api.DTOs;

public record RegisterRequest(string Name, string Email, string Password, string Mobile, string WorkStatus);
public record RegisterResponse(string UserId, string Token, string Message);
public record LoginRequest(string Email, string Password);
public record OtpSendRequest(string Mobile);
public record OtpVerifyRequest(string Mobile, string Otp);
public record GoogleLoginRequest(string GoogleToken);
public record ForgotPasswordRequest(string Email);
public record ResetPasswordRequest(string ResetToken, string NewPassword);
public record AuthUserDto(string Id, string Name, string Role);
public record LoginResponse(string Token, AuthUserDto User);
public record MessageResponse(string Message);
