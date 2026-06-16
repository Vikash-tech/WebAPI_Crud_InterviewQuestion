using Entities;
using Entities.APIService;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Respository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IConfiguration _configuration;

        public EmployeeRepository(IConfiguration configuration)
        {
            this._configuration = configuration;
        }

        private string SqlConnection()
        {
            return _configuration.GetConnectionString("Testing").ToString();
        }

        public async Task<List<Employee>> GetEmployee()
        {
            List<Employee> employees = new List<Employee>();
            APIResponse response = new APIResponse();   
            using (var con = new SqlConnection(this.SqlConnection()))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("Usp_Crud_Operation", con);
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("Action", "Read");
                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        if(dt.Rows.Count > 0)
                        {
                            foreach(DataRow dr in dt.Rows)
                            {
                                Employee emp = new Employee();

                                emp.Id = Convert.ToInt32(dr["Id"]);
                                emp.Emp_Name = dr["Emp_Name"].ToString();
                                emp.Emp_Last = dr["Emp_Last"].ToString();
                                emp.Address = dr["Address"].ToString();
                                emp.Mobile = Convert.ToChar(dr["Mobile"]);

                                employees.Add(emp);
                            }
                        }
                    }   
                    
                }catch (Exception ex)
                {                
                    throw new Exception(ex.Message);
                }
                finally
                {
                    con.Close(); // Close the connection in a finally block to ensure it is closed even if an exception occurs
                }

            }
            return employees;
        }


        public Task<string> DeleteEmployee(int Id)
        {
            throw new NotImplementedException();
        }

       

        public Task<string> InsertEmployee(Employee parameter)
        {
            throw new NotImplementedException();
        }

        public Task<string> UpdateEmployee(Employee parameter)
        {
            throw new NotImplementedException();
        }
    }
}
