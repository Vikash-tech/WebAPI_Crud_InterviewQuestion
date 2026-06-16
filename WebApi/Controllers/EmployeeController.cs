using Entities;
using Entities.APIService;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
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
        public async Task<IActionResult> GetEmpList(int Id)
        {
            APIResponse response = new APIResponse();
            List<Employee> employees = new List<Employee>();
            try
            {
                employees = await _employeeRepository.GetEmployee(Id);
                response.Result = JsonConvert.SerializeObject(employees);
                response.StatusCode = System.Net.HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                response.Result = ex.Message;
                response.StatusCode = System.Net.HttpStatusCode.InternalServerError;
            }
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> InsertEmployee (Employee employee)
        {
            APIResponse response = new APIResponse();
            try
            {
                string Data = await _employeeRepository.InsertEmployee(employee);
                response.Result = JsonConvert.SerializeObject(Data);
                response.StatusCode = System.Net.HttpStatusCode.OK;
            }
            catch(Exception ex)
            {
                response.Result = ex.Message;
                response.StatusCode = System.Net.HttpStatusCode.InternalServerError;
            }
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateEmployee (Employee employee)
        {
            APIResponse response = new APIResponse();
            try
            {
                string Data = await _employeeRepository.UpdateEmployee(employee);
                response.Result = JsonConvert.SerializeObject(Data);
                response.StatusCode=System.Net.HttpStatusCode.OK;

            }
            catch(Exception ex)
            {
                response.Result = ex.Message;
                response.StatusCode=System.Net.HttpStatusCode.InternalServerError;  
            }
            return Ok(response);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteEmployee(int Id)
        {
            APIResponse response = new APIResponse();
            try
            {
                string Data = await _employeeRepository.DeleteEmployee(Id);
                response.Result = JsonConvert.SerializeObject(Data);
                response.StatusCode=System.Net.HttpStatusCode.OK;

            }
            catch (Exception ex)
            {
                response.Result = ex.Message;
                response.StatusCode=System.Net.HttpStatusCode.InternalServerError;
            }
            return Ok(response);
        }



        [HttpGet]
        [Route("Testing")]
        public async Task<IActionResult> GetAnyList(int Id)
        {
            APIResponse response = new APIResponse();
            List<dynamic> ReceivedList = new List<dynamic>();
            try
            {
                ReceivedList = await _employeeRepository.AnyListtoGet(Id);
               
                response.Result = JsonConvert.SerializeObject(ReceivedList);
                response.StatusCode = System.Net.HttpStatusCode.OK;
            }
            catch(Exception ex)
            {
                response.Result = ex.Message;
                response.StatusCode = System.Net.HttpStatusCode.InternalServerError;
            }
            return Ok(response);
        }
    }
}
