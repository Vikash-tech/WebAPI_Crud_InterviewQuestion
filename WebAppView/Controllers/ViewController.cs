using Entities;
using Entities.APIService;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using WebApiCurd_StoreProcedure.Controllers;

namespace WebApi_Crud.Controllers
{
    public class ViewController : Controller
    {
        private readonly HttpClient _httpClient;
        public ViewController(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://localhost:7030/");
        }

        public async Task<IActionResult> Index(int id)
        {
            try
            {
                APIResponse aPIResponse = new APIResponse();
                var response = await _httpClient.GetAsync("Employee/Index");
                if (response.IsSuccessStatusCode)
                {                   
                    var employeesList = JsonConvert.DeserializeObject<List<Employee>>(aPIResponse.Result);
                    return View(employeesList);
                }
            }
            catch (Exception ex)
            {
                // Handle the exception appropriately, perhaps log it
                return View("Error");
            }
        }
    }
}
