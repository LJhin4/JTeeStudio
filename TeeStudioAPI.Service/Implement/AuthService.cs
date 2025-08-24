using TeeStudioAPI.Database.Context;
using TeeStudioAPI.Database.Models;
using TeeStudioAPI.Service.Interface;
using Microsoft.EntityFrameworkCore;
using Google.Apis.Auth;
using Microsoft.Extensions.Configuration;
using TeeStudioAPI.Database.Object;
using System;
using System.Text;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace TeeStudioAPI.Service.Implement;

public class AuthService : IAuthService
{
    private readonly EComDbContext _db;
    private readonly IConfiguration _config;
    private readonly EmailService _emailService;

    public AuthService(EComDbContext db, IConfiguration config, EmailService emailService)
    {
        _db = db;
        _config = config;
        _emailService = emailService;
    }

    public async Task<Result<string>> GoogleLoginAsync(string idToken, ClientTypeEnum clientType)
    {
        GoogleJsonWebSignature.Payload payload;
        try
        {
            payload = await GoogleJsonWebSignature.ValidateAsync(idToken);
        }
        catch
        {
            return new Result<string>() { Success = false, Message = "Invalid Google token." };
        }

        var userAuth = await _db.UserAuthentications
            .FirstOrDefaultAsync(x => x.Provider == "Google" && x.ProviderUserId == payload.Subject && x.ClientType == clientType);

        User? user = null;

        if (userAuth != null)
        {
            user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userAuth.UserId);
            if (user == null)
                return new Result<string>() { Success = false, Message = "User not found." };

            user.LastLoginOn = DateTime.Now;
            user.ModifiedOn = DateTime.Now;
            userAuth.LastLoginOn = DateTime.Now;
            userAuth.ModifiedOn = DateTime.Now;
            await _db.SaveChangesAsync();
        }
        else
        {
            user = await _db.Users.FirstOrDefaultAsync(u => u.Email == payload.Email);
            if (user == null)
            {
                user = new User
                {
                    Email = payload.Email,
                    EmailVerified = payload.EmailVerified,
                    FullName = payload.Name,
                    ProfileAvatarUrl = payload.Picture,
                    UserStatus = 1,
                    CreatedOn = DateTime.Now,
                    ModifiedOn = DateTime.Now,
                    LastLoginOn = DateTime.Now,
                    RecordStatus = 1
                };
                _db.Users.Add(user);
                await _db.SaveChangesAsync();
            }
            else
            {
                user.LastLoginOn = DateTime.Now;
                user.ModifiedOn = DateTime.Now;
                await _db.SaveChangesAsync();
            }

            var newUserAuth = new UserAuthentication
            {
                UserId = user.Id,
                Provider = "Google",
                ProviderUserId = payload.Subject,
                ClientType = clientType,
                CreatedOn = DateTime.Now,
                ModifiedOn = DateTime.Now,
                LastLoginOn = DateTime.Now,
                RecordStatus = 1
            };
            _db.UserAuthentications.Add(newUserAuth);
            await _db.SaveChangesAsync();
        }

        // Trả về JWT token nếu cần
        var token = GenerateJwtToken(user);
        return new Result<string>() { Success = true, Message = "Success.", Data = token };
    }

    private string GenerateJwtToken(User user)
    {
        // Tùy chỉnh claims và key theo hệ thống của bạn
        var claims = new[]
        {
            new System.Security.Claims.Claim("UserId", user.Id.ToString()),
            new System.Security.Claims.Claim("Email", user.Email)
        };

        var key = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
            System.Text.Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new Microsoft.IdentityModel.Tokens.SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(2),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}