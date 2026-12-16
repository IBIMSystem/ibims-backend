using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Badger;

public class VerySecure
{
    private PasswordHasher<string> hasher;
    private string secret = "https://stackoverflow.com/questions/16072709/converting-string-to-byte-array-in-c-sharp";
    private SymmetricSecurityKey asymmetricSecurityKey;
    private SigningCredentials signingCredentials;
    private JwtSecurityTokenHandler tokenHandler;
    public VerySecure()
    {
        hasher = new PasswordHasher<string>();
        this.tokenHandler = new();
        asymmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        signingCredentials = new(asymmetricSecurityKey,SecurityAlgorithms.HmacSha512);
    }

    public string HashPassword(string email, string password)
    {
        return hasher.HashPassword(email, password);
    }
    public bool ValidatePassword(string name, string hash, string password)
    {
        var result = hasher.VerifyHashedPassword(name, hash, password);
        if (result == PasswordVerificationResult.Success)
        {
            return true;
        }
        else if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            Console.WriteLine($"Password needs rehashing.");
            return true;
        }
        return false;
    }

    public string MakeNewJwtToken(UserEntity user)
    {
        var claims = new List<Claim>()
        {
            new Claim(JwtRegisteredClaimNames.Sub,user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email,user.Email),
            new Claim(JwtRegisteredClaimNames.Name,user.Name)
        };
        return tokenHandler.WriteToken(new JwtSecurityToken(
            issuer: "",
            audience: "",
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddDays(1),
            signingCredentials: signingCredentials
        ));
    }
    
    public bool DecodeJwtToken(HttpContext httpContext,out string? sub,out string? email,out string? name)
    {
        string? token = httpContext.Request.Cookies["Authorization"];
        sub = null;
        email=null;
        name = null;
        if (token == null)
        {
            return false;
        }
        var jwttoken = tokenHandler.ReadJwtToken(token);
        foreach (var claim in jwttoken.Claims)
        {
            var ctype = claim.Type;
            switch (ctype)
            {
                case JwtRegisteredClaimNames.Sub:
                    sub = claim.Value;
                    break;
                case JwtRegisteredClaimNames.Email:
                    email = claim.Value;
                    break;
                case JwtRegisteredClaimNames.Name:
                    name = claim.Value;
                    break;
            }
        }
        if (sub == null || name == null | email == null)
        {
            return false;
        }
        
        return true;
    }

}