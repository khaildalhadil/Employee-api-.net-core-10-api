using Microsoft.AspNetCore.Mvc;
using WebApplicationAPI.DTOs.EmployeeDTOs;
using WebApplicationAPI.model;

namespace WebApplicationAPI.Controllers
{
    [ApiController]
    [Route("/api/employees")]
    public class EmployeeController : Controller
    {
        private List<Employee> employees;

        [HttpGet]
        public List<Employee> GetEmployees()
        {
            return this.employees;
        }

        [HttpGet("/{id}")]
        public Employee? GetEmployeeById(String id)
        {
            Employee? employee = employees.FirstOrDefault(e => e.Id == id);
            if (employee == null) { return null; }
            return employee;
        }

        [HttpPost]
        public Employee AddEmployee([FromBody] EmployeeResponse employee)
        {

            
            Employee em = ConvertDTOsEmployee(employee);
            Console.WriteLine(em);
            employees.Add(em);
            return em;

        }


        public Employee ConvertDTOsEmployee(EmployeeResponse employee)
        {
            String id = employees == null? "1": employees.Count.ToString();
            return new Employee() { Id = id, Name = employee.Name, Address = employee.Address };
        }

    }
}

