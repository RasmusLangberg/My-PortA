namespace My_PortA.Model;

   //Properties
public class User
{
    public int UserId { get; set; }
    public string Username { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public UserRole Role { get; set; }
    public string Password { get; private set; }

    //Konstruktør = nyt brugerobjekt oprettes
    public User(
        string username,
        string firstName,
        string lastName,
        UserRole role,
        string password)
    {
        Username = username;
        FirstName = firstName;
        LastName = lastName;
        Role = role;
        Password = password;
    }
    
    //Gør det muligt at ændre adgangskoden på en user
    public void SetPassword(string password)
    {
        Password = password;
    }
}