using Microsoft.Maui.Storage;
using System.Security.Cryptography;
using System.Text;

public static class PinService
{
    private const string PinKey = "user_pin";

    public static async Task SetPinAsync(string pin)
    {
        string hash = Hash(pin);
        await SecureStorage.SetAsync(PinKey, hash);
    }

    public static async Task<bool> VerifyPinAsync(string pin)
    {
        var storedHash = await SecureStorage.GetAsync(PinKey);
        return storedHash == Hash(pin);
    }

    public static async Task<bool> HasPinAsync()
    {
        return await SecureStorage.GetAsync(PinKey) != null;
    }

    private static string Hash(string input)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        return Convert.ToBase64String(bytes);
    }
}