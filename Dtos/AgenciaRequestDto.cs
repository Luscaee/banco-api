using System.ComponentModel.DataAnnotations;

public record AgenciaRequestDto(
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, MinimumLength = 3)]
    string Nome,

    [Required]
    [MaxLength(14)]
    string Cidade
);