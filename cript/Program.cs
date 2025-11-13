using System;
using System.Security.Cryptography;
using System.Text;

class Program
{
    static void Main()
    {
        Console.WriteLine("Digite sua connection string:");
        var plainText = Console.ReadLine() ?? "";

        var encrypted = ProtectedData.Protect(
            Encoding.UTF8.GetBytes(plainText),
            null,
            DataProtectionScope.CurrentUser
        );

        Console.WriteLine("\nConnection String Criptografada (base64):\n");
        Console.WriteLine(Convert.ToBase64String(encrypted));
    }
}