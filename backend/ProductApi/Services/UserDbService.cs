using ProductApi.Data;
using ProductApi.Models;

namespace ProductApi.Services
{
    public class UserDbService : IUserService
    {
        private readonly UserDbContext _context;

        public UserDbService(UserDbContext context)
        {
            _context = context;
        }

        public IEnumerable<USER> GetAll()
        {
            return _context.Users.ToList();
        }

        public USER? GetById(int id)
        {
            return _context.Users.FirstOrDefault(u => u.UserId == id);
        }

        public USER Create(USER user)
        {
            // บังคับให้เป็น 0 เพื่อส่งให้ SQL Server รันเลข Identity เอง
            user.UserId = 0;

            _context.Users.Add(user);
            _context.SaveChanges();
            return user;
        }

        public bool Update(int id, USER user)
        {
            var existing = _context.Users.FirstOrDefault(u => u.UserId == id);
            if (existing is null) return false;

            existing.FullName = user.FullName;
            existing.Gmail = user.Gmail;
            existing.Password = user.Password;

            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var existing = _context.Users.FirstOrDefault(u => u.UserId == id);
            if (existing is null) return false;

            _context.Users.Remove(existing);
            _context.SaveChanges();
            return true;
        }
    }
}