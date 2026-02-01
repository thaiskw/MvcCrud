using MvcCrud.Models;

namespace MvcCrud.Services
{
    public class UserService
    {
        //Lista que será armazenada os usuarios
        private List<User> users = new();
        private int nextId = 1;

        //Método para adicionar um novo usuário
        public bool AddUser(string name, string email)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
                return false;

            users.Add(new User
            {
                Id = nextId++,
                Name = name,
                Email = email
            });

            return true;
        }

        //Método para obter todos os usuários
        public List<User> GetAll()
        {
            return users;
        }

        //Método para obter um usuário por ID
        public User? GetById(int id)
        {
            return users.FirstOrDefault(u => u.Id == id);
        }

        //Método para atualizar um usuário existente
        public bool UpdateUser(int id, string name, string email)
        {
            var user = GetById(id);
            if (user == null) return false;

            user.Name = name;
            user.Email = email;
            return true;
        }

        //Método para remover um usuário por ID
        public bool Remove(int id)
        {
            var user = GetById(id);
            if (user == null) return false;

            users.Remove(user);
            return true;
        }
    }
}
