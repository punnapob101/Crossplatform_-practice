using System.Collections.Generic;
using System.Linq;
using ProductApi.Models;
using ProductApi.Data;

namespace ProductApi.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<User> GetAll()
        {
            return _context.Users.ToList();
        }

        public User? GetById(int id)
        {
            return _context.Users.FirstOrDefault(u => u.UserId == id);
        }

        public User Create(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
            return user;
        }

        public bool Update(int id, User user)
        {
            var existingUser = _context.Users.FirstOrDefault(u => u.UserId == id);
            if (existingUser == null)
                return false;

            existingUser.Username = user.Username;
            existingUser.Role = user.Role;
            existingUser.FullName = user.FullName;
            existingUser.Email = user.Email;
            existingUser.Phone = user.Phone;

            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var existingUser = _context.Users.FirstOrDefault(u => u.UserId == id);
            if (existingUser == null)
                return false;

            _context.Users.Remove(existingUser);
            _context.SaveChanges();
            return true;
        }
    }
}