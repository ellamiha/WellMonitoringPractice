using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using WellMonitoringPractice.Data;

namespace WellMonitoringPractice.Auth;

public class LoginService(MonitoringDbContext db, SymmetricSecurityKey key)
{
    private readonly PasswordHasher<AppUser> _hasher = new();

    public string? GetToken(string login, string password)
    {
        var user = db.Users.SingleOrDefault(u => u.Login == login);
        if (user == null || _hasher.VerifyHashedPassword(user, user.PasswordHash, password)
            == PasswordVerificationResult.Failed)
            return null;

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Login),
            new Claim(ClaimTypes.Role, user.Role)
        };
        var token = new JwtSecurityToken("well-api", "well-client", claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public void CreateLocalAccounts()
    {
        foreach (var (login, role) in new[] { ("admin", "Admin"), ("user", "User") })
        {
            if (db.Users.Any(u => u.Login == login))
                continue;

            var password = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
            var user = new AppUser { Login = login, Role = role };
            user.PasswordHash = _hasher.HashPassword(user, password);
            db.Users.Add(user);
            db.SaveChanges();
            Console.WriteLine($"{login} {password}");
        }
    }
}
