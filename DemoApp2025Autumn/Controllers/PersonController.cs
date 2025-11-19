using DemoApp2025Autumn.Shared;
using Microsoft.AspNetCore.Mvc;

namespace DemoApp2025Autumn.App.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly IPersonService _personService;

        public PersonController(IPersonService personService)
        {
            _personService = personService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Person>>> GetAll()
        {
            var people = await _personService.GetPeople();
            return Ok(people);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Person>> Get(string id)
        {
            var person = await _personService.GetPersonById(id);

            if (person is null)
            {
                return NotFound();
            }

            return Ok(person);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Person person)
        {
            var existingPerson = await _personService.GetPersonById(person.Id);

            if (existingPerson is not null)
            {
                return Conflict();
            }

            await _personService.AddPerson(person);

            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] Person person)
        {
            if (id != person.Id)
            {
                return BadRequest();
            }

            var oldPerson = await _personService.GetPersonById(id);

            if (oldPerson is null)
            {
                return NotFound();
            }

            await _personService.UpdatePerson(person);

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var existingPerson = await _personService.GetPersonById(id);

            if (existingPerson is null)
            {
                return NotFound();
            }

            await _personService.DeletePerson(id);

            return Ok();
        }
    }
}
