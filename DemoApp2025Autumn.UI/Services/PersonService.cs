using System.Net.Http.Json;
using DemoApp2025Autumn.Shared;

namespace DemoApp2025Autumn.UI.Services;

public class PersonService : IPersonService
{
    private readonly HttpClient _httpClient;

    public PersonService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Person>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Person>>("/person");
    }

    public async Task AddPersonAsync(Person person)
    {
        await _httpClient.PostAsJsonAsync("/person", person);
    }

    public async Task<Person> GetPersonByIdAsync(string id)
    {
        return await _httpClient.GetFromJsonAsync<Person>($"/person/{id}");
    }

    public async Task DeleteAsync(string id)
    {
        await _httpClient.DeleteAsync($"/person/{id}");
    }

    public async Task UpdateAsync(string id, Person person)
    {
        await _httpClient.PutAsJsonAsync($"/person/{id}", person);
    }
}