using DemoApp2025Autumn.Shared;

namespace DemoApp2025Autumn.App
{
    public interface IPersonService
    {
        Task<Person> GetPersonById(string id);
        Task<List<Person>> GetPeople();
        Task AddPerson(Person person);
        Task UpdatePerson(Person person);
        Task DeletePerson(string id);
    }
}
