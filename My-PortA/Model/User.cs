using System;


namespace My_PortA.Model;

// Properties
public class User
{
    public int UserId { get; set; }
    public string Username { get; set; }                  //Brugerens unikke ID, loginoplysninger og personligeoplysninger og rolle
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public UserRole Role { get; set; }
    public string Password { get; private set; }

    // Konstruktør = nyt brugerobjekt oprettes
    public User(
        string username,
        string firstName,
        string lastName,
        UserRole role,
        string password)
    { 

        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Brugernavn må ikke være tomt.");               //Exceptions der sørger for at de nødvendige felter ikke er tomme

        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("Fornavn må ikke være tomt.");

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Efternavn må ikke være tomt.");

        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Adgangskode må ikke være tom.");

        Username = username;
        FirstName = firstName;
        LastName = lastName;
        Role = role;
        Password = password;
    }




    //Gør det muligt at ændre adgangskoden på en user
    public void SetPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Adgangskode må ikke være tom.");
        Password = password;
    }
}