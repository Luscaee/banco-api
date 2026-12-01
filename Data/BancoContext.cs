using Microsoft.EntityFrameworkCore;
namespace bancoapi.Data;

public class BancoContext : DbContext
{
    public BancoContext(DbContextOptions<BancoContext> options) : base(options)
    {
    }
}