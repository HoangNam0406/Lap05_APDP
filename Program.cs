using System;
using Lap05_APDP;
namespace Lap05_APDP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var userManager = new UserManager();

            Console.WriteLine("=== User Management Demo ===");

            try
            {
                Console.WriteLine("Registering user: testUser / password123");
                bool registered = userManager.Register("testUser", "password123");
                Console.WriteLine($"Register result: {registered}");

                Console.WriteLine("Login with correct credentials: testUser / password123");
                bool loginOk = userManager.Login("testUser", "password123");
                Console.WriteLine($"Login result: {loginOk}");

                Console.WriteLine("Login with wrong password: testUser / wrong");
                bool loginFail = userManager.Login("testUser", "wrong");
                Console.WriteLine($"Login result: {loginFail}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
