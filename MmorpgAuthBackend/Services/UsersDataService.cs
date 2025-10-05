using MmorpgAuth.Data;
using MmorpgAuthBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace MmorpgAuthBackend.Services
{
    public class UsersDataService
    {
        private readonly AppDbContext _context;

        public UsersDataService(AppDbContext context)
        {
            _context = context;
        }

        // Получение пользователя по имени пользователя
        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            var query = from u in _context.users
                        where u.Username == username
                        select u;

            return await query.FirstOrDefaultAsync();
        }

        public async Task<User?> GetUserByRefreshTokenAsync(string refreshToken)
        {
            var query = from u in _context.users
                        where u.RefreshToken == refreshToken
                        select u;

            return await query.FirstOrDefaultAsync();
        }

        // Добавление нового пользователя
        public async Task AddUserAsync(User user)
        {
            _context.users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(User user)
        {
            _context.users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(User user)
        {
            _context.users.Remove(user);
            await _context.SaveChangesAsync();
        }
    }
}
