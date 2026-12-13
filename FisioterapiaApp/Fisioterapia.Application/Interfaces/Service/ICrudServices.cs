namespace Fisioterapia.Application.Interfaces.Service;

public interface IReadDto
{
    int Id { get; }
}

public interface ICrudServices<TRead, TCreate> where TRead : IReadDto
{
    Task<IEnumerable<TRead>> GetAll();
    Task<TRead> GetById(int id);
    Task<TRead> Add(TCreate dto);
    Task Update(int id, TCreate dto);
    Task Delete(int id);
}
