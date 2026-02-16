using Microsoft.EntityFrameworkCore;
using MvcCrud.Models;

namespace MvcCrud.Data
{
    public class AppDbContext : DbContext
    {
        //Construtor da classe AppDbContext que recebe as opções de configuração do banco de dados e passa para a classe base DbContext
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        //Cria a tabela Users no banco de dados pegando os dados da model User
        public DbSet<User> Users { get; set; }
    }
}
