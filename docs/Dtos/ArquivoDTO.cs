using System.ComponentModel.DataAnnotations;

namespace docs.Dtos;



public class RespostaEnvelopeDto<T>
{
    public T? DadosResposta { get; set; }

    /// <summary>Data e hora da resposta no fuso horário UTC (dd/MM/yyyy HH:mm:ss).</summary>
    public string TimestampResposta { get; set; } = string.Empty;

    public string TempoDaResposta { get; set; } = string.Empty;
}




// 1. DTO DE ENTRADA (Cadastro - POST)
// Recebe apenas o que o cliente envia e valida os campos obrigatórios
public class CriarUsuarioDto
{
    [Required(ErrorMessage = "O campo nome é obrigatório.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo email é obrigatório.")]
    [EmailAddress(ErrorMessage = "O formato do email é inválido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo senha é obrigatório.")]
    [MinLength(6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres.")]
    public string Senha { get; set; } = string.Empty;
}

// 2. DTO DE ENTRADA (Atualização - PUT)
public class AtualizarUsuarioPutDto
{
    [Required(ErrorMessage = "O campo nome é obrigatório.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo email é obrigatório.")]
    [EmailAddress(ErrorMessage = "O formato do email é inválido.")]
    public string Email { get; set; } = string.Empty;
}

// 3. MODELO INTERNO (Armazenado no Dictionary / Banco em memória)
// Guarda a senha (em projeto real, seria o hash) e a data como DateTime real em UTC
public class UsuarioInterno
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}

// 4. DTO DE RESPOSTA (Saída - GET, POST, PUT, PATCH)
// Não expõe a senha e formata a data UTC como string "dd/MM/yyyy HH:mm:ss"
public class UsuarioResponseDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool Ativo { get; set; }

    /// <summary>Data e hora de criação no fuso horário UTC (formato: dd/MM/yyyy HH:mm:ss).</summary>
    public string CriadoEm { get; set; } = string.Empty;

    // Método auxiliar para converter o modelo interno em DTO de resposta sem repetir código
    public static UsuarioResponseDto FromInterno(UsuarioInterno u) => new()
    {
        Id = u.Id,
        Nome = u.Nome,
        Email = u.Email,
        Ativo = u.Ativo,
        CriadoEm = u.CriadoEm.ToUniversalTime().ToString("dd/MM/yyyy HH:mm:ss")
    };
}
