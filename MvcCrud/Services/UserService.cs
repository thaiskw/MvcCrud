using MvcCrud.Models;
using MvcCrud.Data;
using Microsoft.EntityFrameworkCore;
namespace MvcCrud.Services
{
    public class UserService
    {
        //Injeção de dependência (DI) do AppDbContext para acessar o banco de dados
        private readonly AppDbContext _context;
        public UserService(AppDbContext banco)
        {
            _context = banco;
        }

        //Método para adicionar um novo usuário
        public async Task AddUserAsync(string name, string email)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
                return;

            var user = new User
            {
                Name = name,
                Email = email
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        //Método para obter todos os usuários
        public Task<List<User>> GetAllAsync()
        {
            return _context.Users.ToListAsync();
        }

        //Método para obter um usuário por ID
        public Task<User?> GetByIdAsync(int id)
        {
            return _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        }

        //Método para atualizar um usuário existente
        public async Task UpdateUserAsync(int id, string name, string email)
        {
            var user = await GetByIdAsync(id);
            if (user == null) return;

            user.Name = name;
            user.Email = email;
            
            await _context.SaveChangesAsync();
        }

        //Método para remover um usuário por ID
        public async Task RemoveAsync(int id)
        {
            var user = await GetByIdAsync(id);
            if (user == null) return;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
    }
}
