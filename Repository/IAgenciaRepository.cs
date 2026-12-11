public interface IAgenciaRepository
{
    Task<List<Agencia>> GetAllAsync(bool incluirInativas);
    Task<Agencia?> GetByIdAsync(int id);
    Task<Agencia> CreateAsync(Agencia agencia);
    Task UpdateAsync(Agencia agencia);
    Task<bool> ExistsAsync(string nome, string cidade, int? idIgnorado = null);
}