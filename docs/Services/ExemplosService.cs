using docs.Repositories;

namespace docs.Services;

public class ExemplosService(ExemplosRepository repository)
{
    // private readonly ExemplosRepository _repository;

    // public ExemplosService(ExemplosRepository repository)
    // {
    //     _repository = repository;
    // }
    // service com validação das regras de negócio
    public List<ExemplosDtoResponse> GetAll()
    {
        // Ter regras de negócio
        // validações extras
        // qualquer outra lógica

        var result = repository.GetAll();

        // Outras validações
        // Outras transformações dos dados

        return result.Select(item => new ExemplosDtoResponse(item.Key, item.Value.Nome, item.Value.Tipo, item.Value.Descricao, item.Value.UsuariosAutorizados)).ToList();
    }

    public sealed record ExemplosDtoResponse(int Id, string Nome, string Tipo, string? Descricao, List<string>? UsuariosAutorizados);
    // Service chama o repository, que acessa o BD
}
