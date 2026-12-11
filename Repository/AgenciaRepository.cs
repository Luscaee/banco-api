using banco_api.Data;
using Microsoft.EntityFrameworkCore;

public class AgenciaRepository : IAgenciaRepository
{
    private readonly BancoContext _context;

    public AgenciaRepository(BancoContext context)
    {
        _context = context;
    }

    public async Task<List<Agencia>> GetAllAsync(bool incluirInativas = false)
    {
        var query = _context.Agencias.AsNoTracking();

        if (!incluirInativas)
            query = query.Where(a => a.Ativo);

        return await query.ToListAsync();
    }

    public async Task<Agencia?> GetByIdAsync(int id)
        => await _context.Agencias.FindAsync(id);

    public async Task<Agencia> CreateAsync(Agencia agencia)
    {
        _context.Agencias.Add(agencia);
        await _context.SaveChangesAsync();
        return agencia;
    }

    public async Task UpdateAsync(Agencia agencia)
    {
        _context.Agencias.Update(agencia);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(string nome, string cidade, int? idIgnorado = null)
        => await _context.Agencias.AnyAsync(a => 
            a.Nome == nome && a.Cidade == cidade && a.Id != idIgnorado);
}