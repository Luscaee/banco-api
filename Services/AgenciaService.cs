using banco_api.Exceptions;

public class AgenciaService : IAgenciaService
{
    private readonly IAgenciaRepository _repository;

    public AgenciaService(IAgenciaRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<AgenciaResponseDto>> GetAllAsync(bool incluirInativas)
    {
        var agencias = await _repository.GetAllAsync(incluirInativas);
        return agencias.Select(Mapper).ToList();
    }

    public async Task<AgenciaResponseDto> GetByIdAsync(int id)
        => Mapper(await GetEntityAsync(id));

    public async Task<AgenciaResponseDto> CreateAsync(AgenciaRequestDto dto)
    {
        var (nome, cidade) = Normalize(dto);

        if (await _repository.ExistsAsync(nome, cidade))
            throw new RegraNegocioException("Já existe uma agência com esse nome e cidade.");

        var nova = new Agencia { Nome = nome, Cidade = cidade };

        var criada = await _repository.CreateAsync(nova);
        return Mapper(criada);
    }

    public async Task DeactivateAsync(int id)
    {
        var agencia = await GetEntityAsync(id);
        
        if (!agencia.Ativo)
        {
            throw new ConflitoException($"A agência do ID {id} já está inativa.");
        }

        agencia.Ativo = false;
        await _repository.UpdateAsync(agencia);
    }

    public async Task ActivateAsync(int id)
    {
        var agencia = await GetEntityAsync(id);

        if (agencia.Ativo)
        {
            throw new ConflitoException($"A agência do ID {id} já está ativa.");
        }

        agencia.Ativo = true;
        await _repository.UpdateAsync(agencia);
    }

    public async Task<AgenciaResponseDto> UpdateAsync(int id, AgenciaRequestDto dto)
    {
        var agencia = await GetEntityAsync(id);
        var (nome, cidade) = Normalize(dto);

        if (await _repository.ExistsAsync(nome, cidade, id))
            throw new RegraNegocioException("Já existe uma agência com esse nome nessa cidade.");

        agencia.Nome = nome;
        agencia.Cidade = cidade;

        await _repository.UpdateAsync(agencia);
        return Mapper(agencia);
    }

    private static (string nome, string cidade) Normalize(AgenciaRequestDto dto)
        => (dto.Nome.Trim(), dto.Cidade.Trim());

    private async Task<Agencia> GetEntityAsync(int id)
    {
        return await _repository.GetByIdAsync(id)
            ?? throw new NaoEncontradoException($"Agência com id {id} não encontrada");;
    }
    private static AgenciaResponseDto Mapper(Agencia agencia) => 
        new(agencia.Id, agencia.Nome, agencia.Cidade, agencia.Ativo);
}