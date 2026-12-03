namespace docs.Repositories;

public class ExemplosRepository(Dictionary<int, ExemploDto> repository)
{
    public IEnumerable<KeyValuePair<int, ExemploDto>> GetAll()
    {
        return repository.Select(item => item);
    }
}