using Microsoft.EntityFrameworkCore;

namespace banco_api.Data;

public class BancoContext : DbContext
{
    public BancoContext(DbContextOptions<BancoContext> options) : base(options)
    {
    }
}