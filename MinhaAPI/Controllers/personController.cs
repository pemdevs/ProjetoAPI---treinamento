using Microsoft.AspNetCore.Mvc;
using MinhaAPI.Models;

namespace MinhaAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class personController : ControllerBase
    {
        private static List<Person> persons = new List<Person>();
        [HttpGet]
        public IActionResult Get()
        {
            persons.Add(new Person
            {
                ID = 1,
                Name = "Mathew",
                LastName = "Jones",
                Age = 31,
                Gender = "Male"
            });
            return Ok(persons);
        }
        
        [HttpPost]
        public IActionResult Create(Person person)
        {
            persons.Add(person);
            return CreatedAtAction(nameof(Get), new{id = person.ID}, person);
        }
    }
}