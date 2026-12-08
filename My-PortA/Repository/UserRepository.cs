using Microsoft.Data.SqlClient;
using My_PortA.Database;
using System.Data;
using My_PortA.Model;

namespace My_PortA.Repository;

public class UserRepository : IUserRepository
{
    private readonly string _connectionString;

    public UserRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    
 
    public async Task CreateUser(User user)
    {
        // Åbner forbindelsen gennem den fælles DatabaseConnection-klasse.
        await DatabaseConnection.OpenConnectionAsync();

        // Angiver procedurens navn og forbindelsen, den skal bruge.
        // using sørger for, at command bliver ryddet op, når metoden slutter.
        using var command = new SqlCommand(
            "UspCreateUser", DatabaseConnection.Connection);

        // Fortæller, at navnet henviser til en stored procedure.
        command.CommandType = System.Data.CommandType.StoredProcedure;

        // Sender brugerens oplysninger til procedurens parametre.
        command.Parameters.AddWithValue("@Username", user.Username);
        command.Parameters.AddWithValue("@FirstName", user.FirstName);
        command.Parameters.AddWithValue("@LastName", user.LastName);
        command.Parameters.AddWithValue("@Role", (int)user.Role);
        command.Parameters.AddWithValue("@Password", user.Password);

        // Kører proceduren og gemmer det nye ID på brugerobjektet.
        user.UserId = (int)(await command.ExecuteScalarAsync())!;
    }
    
    
    
 
    public async Task<List<User>> ReadAll()
    {
        // Opretter en tom liste, som de hentede brugere skal lægges i.
        List<User> users = new List<User>();
        
        await DatabaseConnection.OpenConnectionAsync();
        
        using var command = new SqlCommand(
            "UspReadAllUsers", DatabaseConnection.Connection);
        
        command.CommandType = System.Data.CommandType.StoredProcedure;

        // Kører proceduren og modtager en reader, der kan læse resultatets rækker.
        using var reader = await command.ExecuteReaderAsync();

        //Løkken stopper, når der ikke er flere.
        while (await reader.ReadAsync())
        {
            // Opretter et User-objekt med oplysningerne fra den aktuelle række.
           
            User user = new User(
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                (UserRole)reader.GetInt32(4),
                reader.GetString(5));

            // Sætter objektets UserId til det ID, der står i databasen.
            user.UserId = reader.GetInt32(0);
            
            users.Add(user);
        }
        
        return users;
    }

    
    
    
    
    
   public async Task<User?> GetByUsername(string username)
   {
       await DatabaseConnection.OpenConnectionAsync();
       
       using var command = new SqlCommand(
           "UspGetByUsername", DatabaseConnection.Connection);
   
       command.CommandType = System.Data.CommandType.StoredProcedure;
   
       // Sender brugernavnet til procedurens @Username-parameter.
       command.Parameters.AddWithValue("@Username", username);
    
       using var reader = await command.ExecuteReaderAsync();
       
       if (await reader.ReadAsync())
       {
           User user = new User(
               reader.GetString(1),
               reader.GetString(2),
               reader.GetString(3),
               (UserRole)reader.GetInt32(4),
               reader.GetString(5));
           
           user.UserId = reader.GetInt32(0);
   
           return user;
       }
  
       return null;
   }
   
   
   
   
  
   public async Task UpdateUser(User user)
   {
     
       await DatabaseConnection.OpenConnectionAsync();
     
       using var command = new SqlCommand(
           "UspUpdateUser", DatabaseConnection.Connection);

       command.CommandType = System.Data.CommandType.StoredProcedure;

   
       command.Parameters.AddWithValue("@UserId", user.UserId);
       command.Parameters.AddWithValue("@Username", user.Username);
       command.Parameters.AddWithValue("@FirstName", user.FirstName);
       command.Parameters.AddWithValue("@LastName", user.LastName);
        

       
       command.Parameters.AddWithValue("@Role", (int)user.Role);
       command.Parameters.AddWithValue("@Password", user.Password);

        // Kører proceduren, som opdaterer brugeren med det angivne UserId.
        await command.ExecuteNonQueryAsync();
   }
   
    

   
 
   public async Task DeleteUser(int userId)
   {
    
       await DatabaseConnection.OpenConnectionAsync();
       
       using var command = new SqlCommand(
           "UspDeleteUser", DatabaseConnection.Connection);
       
       command.CommandType = System.Data.CommandType.StoredProcedure;

       // Sender ID'et til procedurens @UserId-parameter.
       command.Parameters.AddWithValue("@UserId", userId);

       await command.ExecuteNonQueryAsync();
   }
}