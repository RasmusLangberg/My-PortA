using System.Security.Cryptography;

namespace My_PortA.Model
{
    public class PasswordHasher
    {
        // Antallet af iterationer som PBKDF2 bruger til at beregne hash.
        private const int Iterations = 600000;

        // Længden på det tilfældige salt i bytes.
        private const int SaltSize = 16;

        // Længden på den genererede hash i bytes.
        private const int HashSize = 32;

        // Opretter en hash ud fra brugerens adgangskode.
        public static string HashPassword(string password)
        {
            // Genererer et unikt og tilfældigt salt til adgangskoden.
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            // Beregner hash ved hjælp af PBKDF2 og SHA-256.
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize);

            // Konverterer salt og hash til tekst, så de kan gemmes i databasen.
            string saltString = Convert.ToBase64String(salt);
            string hashString = Convert.ToBase64String(hash);

            // Gemmer algoritme, iterationer, salt og hash samlet i én tekststreng.
            return $"PBKDF2${Iterations}${saltString}${hashString}";
        }

        // Kontrollerer, om en adgangskode matcher den gemte hash.
        public static bool VerifyPassword(string password, string storedHash)
        {
            // Opdeler den gemte streng i dens forskellige dele.
            string[] parts = storedHash.Split('$');

            // Kontrollerer, at hash-formatet er korrekt.
            if (parts.Length != 4 || parts[0] != "PBKDF2")
            {
                return false;
            }

            // Henter iterationer, salt og den oprindelige hash.
            int iterations = int.Parse(parts[1]);
            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] originalHash = Convert.FromBase64String(parts[3]);

            // Beregner en ny hash med den indtastede adgangskode.
            byte[] newHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                originalHash.Length);

            // Sammenligner hasherne på en måde, der beskytter mod timing attacks.
            return CryptographicOperations.FixedTimeEquals(
                originalHash,
                newHash);
        }
    }
}