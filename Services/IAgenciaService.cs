public interface IAgenciaService
{
    Task<List<AgenciaResponseDto>> GetAllAsync(bool incluirInativas);
    Task<AgenciaResponseDto> GetByIdAsync(int id);
    Task<AgenciaResponseDto> CreateAsync(AgenciaRequestDto agencia);
    Task<AgenciaResponseDto> UpdateAsync(int id, AgenciaRequestDto dto);
    Task DeactivateAsync(int id);
    Task ActivateAsync(int id);
}