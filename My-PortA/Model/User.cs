namespace My_PortA.Model;

   //Properties
public class User
{
    public int UserId { get; set; }
    public string Username { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public UserRole Role { get; set; }
    public string PasswordHash { get; private set; }

    //Konstruktør = nyt brugerobjekt oprettes
    public User(
        string username,
        string firstName,
        string lastName,
        UserRole role,
        string passwordHash)
    {
        Username = username;
        FirstName = firstName;
        LastName = lastName;
        Role = role;
        PasswordHash = passwordHash;
    }
    
    // Modtager en færdig hash og gemmer den på brugerobjektet.
   // Selve adgangskoden gemmes ikke her.
    public void SetPasswordHash(string passwordHash)
    {
        PasswordHash = passwordHash;
    }
}