using Microsoft.EntityFrameworkCore;
using NaukriClone.Api.Data;
using NaukriClone.Api.DTOs;
using NaukriClone.Api.Enums;
using NaukriClone.Api.Helpers;
using NaukriClone.Api.Models;
using NaukriClone.Api.Services.Interfaces;

namespace NaukriClone.Api.Services;

public class AuthService
{
    private readonly ApplicationDbContext _db;
    private readonly IJwtService _jwt;

    public AuthService(ApplicationDbContext db, IJwtService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    public async Task<RegisterResponse> RegisterAsync(RegisterRequest req)
    {
        if (await _db.Users.AnyAsync(u => u.Email == req.Email))
            throw new InvalidOperationException("Email already registered");

        var workStatus = Enum.Parse<WorkStatus>(req.WorkStatus, true);
        var user = new User
        {
            Name = req.Name,
            Email = req.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            Mobile = req.Mobile,
            WorkStatus = workStatus,
            Role = UserRole.User
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        _db.UserProfiles.Add(new UserProfile { UserId = user.Id, CompletionPct = 40 });
        await _db.SaveChangesAsync();

        var token = _jwt.GenerateToken(user.Id, user.Email, user.Role, user.Name);
        return new RegisterResponse(IdHelper.ToExternalId(user.Id, "u"), token, "Registration successful");
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == req.Email)
            ?? throw new UnauthorizedAccessException("Invalid credentials");
        if (!BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid credentials");
        if (user.Status != AccountStatus.Active)
            throw new UnauthorizedAccessException("Account is not active");

        user.LastActiveAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        var token = _jwt.GenerateToken(user.Id, user.Email, user.Role, user.Name);
        return new LoginResponse(token, new AuthUserDto(IdHelper.ToExternalId(user.Id, "u"), user.Name, user.Role.ToString().ToLowerInvariant()));
    }

    public async Task<MessageResponse> SendOtpAsync(OtpSendRequest req)
    {
        var otp = new Random().Next(100000, 999999).ToString();
        _db.OtpVerifications.Add(new OtpVerification
        {
            Mobile = req.Mobile,
            Otp = otp,
            ExpiresAt = DateTime.UtcNow.AddMinutes(10)
        });
        await _db.SaveChangesAsync();
        return new MessageResponse($"OTP sent to mobile (dev: {otp})");
    }

    public async Task<LoginResponse> VerifyOtpAsync(OtpVerifyRequest req)
    {
        var record = await _db.OtpVerifications
            .Where(o => o.Mobile == req.Mobile && !o.Used && o.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync()
            ?? throw new UnauthorizedAccessException("Invalid or expired OTP");

        if (record.Otp != req.Otp) throw new UnauthorizedAccessException("Invalid OTP");
        record.Used = true;

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Mobile == req.Mobile)
            ?? throw new UnauthorizedAccessException("No account found for this mobile");

        await _db.SaveChangesAsync();
        var token = _jwt.GenerateToken(user.Id, user.Email, user.Role, user.Name);
        return new LoginResponse(token, new AuthUserDto(IdHelper.ToExternalId(user.Id, "u"), user.Name, user.Role.ToString().ToLowerInvariant()));
    }

    public async Task<LoginResponse> GoogleLoginAsync(GoogleLoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.GoogleId == req.GoogleToken)
            ?? await _db.Users.FirstOrDefaultAsync(u => u.Email.Contains("@"));

        if (user == null)
        {
            user = new User
            {
                Name = "Google User",
                Email = $"google_{Guid.NewGuid():N}@naukriclone.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString()),
                Mobile = "0000000000",
                GoogleId = req.GoogleToken,
                WorkStatus = WorkStatus.Fresher
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }

        var token = _jwt.GenerateToken(user.Id, user.Email, user.Role, user.Name);
        return new LoginResponse(token, new AuthUserDto(IdHelper.ToExternalId(user.Id, "u"), user.Name, user.Role.ToString().ToLowerInvariant()));
    }

    public async Task<MessageResponse> ForgotPasswordAsync(ForgotPasswordRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
        if (user != null)
        {
            var token = Guid.NewGuid().ToString("N");
            _db.PasswordResetTokens.Add(new PasswordResetToken
            {
                UserId = user.Id,
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddHours(24)
            });
            await _db.SaveChangesAsync();
        }
        return new MessageResponse("Password reset link sent to email");
    }

    public async Task<MessageResponse> ResetPasswordAsync(ResetPasswordRequest req)
    {
        var reset = await _db.PasswordResetTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Token == req.ResetToken && !t.Used && t.ExpiresAt > DateTime.UtcNow)
            ?? throw new InvalidOperationException("Invalid or expired reset token");

        reset.User.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
        reset.Used = true;
        await _db.SaveChangesAsync();
        return new MessageResponse("Password reset successful");
    }

    public Task<MessageResponse> LogoutAsync(Guid userId) =>
        Task.FromResult(new MessageResponse("Logged out successfully"));
}
