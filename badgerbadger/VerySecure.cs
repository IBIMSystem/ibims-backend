using Microsoft.AspNetCore.Identity;

namespace Badger;
public class VerySecure
{
    private PasswordHasher<string> hasher;
    public VerySecure()
    {
        hasher = new PasswordHasher<string>();
    }

    public string HashPassword(string name,string hash)
    {
        return hasher.HashPassword(name,hash);
    }
    public bool ValidatePassword(string name,string hash,string password)
    {
        var result = hasher.VerifyHashedPassword(name,hash,password);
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
}