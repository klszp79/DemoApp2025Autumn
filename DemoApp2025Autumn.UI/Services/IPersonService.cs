using DemoApp2025Autumn.Shared;

namespace DemoApp2025Autumn.UI.Services;

public interface IPersonService
{
    Task<List<Person>> GetAllAsync();

    Task AddPersonAsync(Person person);
    
    Task<Person> GetPersonByIdAsync(string id);

    Task DeleteAsync(string id);
    
    Task UpdateAsync(string id, Person person);
}