using ProductApi.Models;

namespace ProductApi.Services
{
    public interface IUserService
    {
        IEnumerable<USER> GetAll();
        USER? GetById(int id);
        USER Create(USER user);
        bool Update(int id, USER user);
        bool Delete(int id);
    }
}