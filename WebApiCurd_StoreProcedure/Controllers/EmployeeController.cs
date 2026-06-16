using Entities;
using Entities.APIService;
using Microsoft.AspNetCore.Mvc;
using Respository;


namespace WebApiCurd_StoreProcedure.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository=employeeRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetEmpList()
        {
            APIResponse response = new APIResponse();
            List<Employee> employees = new List<Employee>();
            try
            {
               // employees = await _employeeRepository.GetEmployee();
               // response.Result = JsonConvert.SerializeObject(employees);
                response.StatusCode = System.Net.HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                response.Result = ex.Message;
                response.StatusCode = System.Net.HttpStatusCode.InternalServerError;
            }
            return Ok(response);
        }
    }
}
