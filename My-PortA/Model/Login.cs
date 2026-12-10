using System;
using System.Collections.Generic;
using System.Text;
using My_PortA.Repository;

namespace My_PortA.Model
{
    public class Login
    {
        // Repository bruges til at hente brugeren fra databasen.
        private readonly IUserRepository _userRepository;

        // Gemmer rollen for den bruger, der er logget ind.
        public UserRole? CurrentUserRole { get; private set; }

        // Constructor modtager UserRepository gennem dependency injection.
        public Login(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // Kontrollerer brugernavn og adgangskode.
        public async Task<bool> AuthenticateUser(string username, string password)
        {
            // Henter brugeren fra databasen ud fra brugernavnet.
            User? user = await _userRepository.GetByUsername(username);

            // Hvis brugeren ikke findes, afvises login.
            if (user == null)
            {
                return false;
            }

            // Kontrollerer den indtastede adgangskode med den gemte adgangskode
            if (user.Password != password )
            {
                return false;
            }

            

            // Login er godkendt. Brugerens rolle gemmes.
            CurrentUserRole = user.Role;
            CurrentUsername = user.Username;

            return true;
        }
        
        public string? CurrentUsername { get; private set; }

        // Kontrollerer, om den aktuelle bruger har Admin rollen.
        public bool IsCurrentUserAdmin()
        {
            return CurrentUserRole == UserRole.Admin;
        }

        // Logger brugeren ud ved at nulstille den aktuelle rolle.
        public void Logout()
        {
            CurrentUserRole = null;
            CurrentUsername = null;
        }
    }
}
