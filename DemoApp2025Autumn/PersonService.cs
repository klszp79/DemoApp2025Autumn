
using DemoApp2025Autumn.Shared;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace DemoApp2025Autumn.App
{
    public class PersonService : IPersonService
    {
        private readonly ILogger<PersonService> _logger;
        private readonly DemoAppContext _dbContext;

        public PersonService(ILogger<PersonService> logger, DemoAppContext dbContext) 
        {
            _logger = logger;
            _dbContext = dbContext;
        }
        public async Task AddPerson(Person person)
        {
            if (person is null)
            {
                return;
            }

            await _dbContext.People.AddAsync(person);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("Person added: {@Person}", person);
        }

        public async Task DeletePerson(string id)
        {
            var person = await _dbContext.People.FindAsync(id);

            if (person is null)
            {
                return;
            }

            _dbContext.Items.RemoveRange(person.Items);
            _dbContext.People.Remove(person);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("Person deleted");
        }

        public async Task<List<Person>> GetPeople()
        {
            return await _dbContext.People.ToListAsync();
        }

        public async Task<Person> GetPersonById(string id)
        {
            var person = await _dbContext.People.FindAsync(id);

            return person;
        }

        public async Task UpdatePerson(Person person)
        {
            var oldPerson = await GetPersonById(person.Id);

            if (oldPerson is not null)
            {
                oldPerson.Name = person.Name;
                oldPerson.EmailAddress = person.EmailAddress;
                oldPerson.Birthday = person.Birthday;
                oldPerson.Items = person.Items;
            }

            _dbContext.People.Update(oldPerson);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("Person updated");
        }
    }
}
