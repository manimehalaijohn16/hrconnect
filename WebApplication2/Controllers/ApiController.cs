using System.Collections.Generic;
using System.Web.Http;

[Authorize]
[RoutePrefix("api/employees")]
public class EmployeeController : ApiController
{
    [HttpGet, Route("")]
    public IEnumerable<string> GetAllEmployees()
    {
        return new string[] { "Sachin", "Kumar", "John" };
    }

    [HttpGet]
    public string GetEmployee(int id)
    {
        return $"Employee {id}";
    }

    [HttpPost]
    public IHttpActionResult AddEmployee([FromBody] string name)
    {
        return Ok($"Employee {name} added successfully");
    }
}
