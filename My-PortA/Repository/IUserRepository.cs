using My_PortA.Model;

namespace My_PortA.Repository;

//Interface opbygget efter CRUD princippet 
// Task Programmet kan vente på database, mens brugerflade stadig reagerer
public interface IUserRepository
{
    Task CreateUser(User user);

    Task<List<User>> ReadAll();

    Task<User?> GetByUsername(string username);

    Task UpdateUser(User user);

    Task DeleteUser(int userId);
}