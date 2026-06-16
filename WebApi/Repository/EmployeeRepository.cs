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

        public async Task<List<Employee>> GetEmployee(int Id)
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
                        if (Id > 0)
                        {
                            cmd.Parameters.AddWithValue("@Action", "ReadById");
                            cmd.Parameters.AddWithValue("@Id", Id);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@Action", "Read");
                        }
                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            foreach (DataRow dr in dt.Rows)
                            {
                                Employee emp = new Employee();

                                emp.Id = Convert.ToInt32(dr["Id"]);
                                emp.Emp_Name = dr["Emp_Name"].ToString();
                                emp.Emp_Last = dr["Emp_Last"].ToString();
                                emp.Address = dr["Address"].ToString();
                                emp.Mobile = dr["Mobile"].ToString();

                                employees.Add(emp);
                            }
                        }
                    }

                }
                catch (Exception ex)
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


        public async Task<string> DeleteEmployee(int Id)
        {
            using (var con = new SqlConnection(this.SqlConnection()))
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                SqlTransaction stins;
                stins = con.BeginTransaction();

                cmd.Connection = con;
                cmd.Transaction = stins;
                try
                {
                    string sSqltext = "Usp_Crud_Operation";
                    cmd.CommandText = sSqltext;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@Action", "Delete");
                    cmd.Parameters.AddWithValue("@Id", Id);
                    cmd.ExecuteNonQuery();
                    stins.Commit();
                    return "Employee Deleted Successfully";
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }

        public async Task<string> InsertEmployee(Employee parameter)
        {
            using var con = new SqlConnection(this.SqlConnection());
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                SqlTransaction stInst;
                stInst = con.BeginTransaction();
                cmd.Connection = con;
                cmd.Transaction = stInst;

                try
                {
                    cmd.CommandText = "Usp_Crud_Operation";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@Action", "Create");
                    cmd.Parameters.AddWithValue("@Id", parameter.Id);
                    cmd.Parameters.AddWithValue("@Emp_Name", parameter.Emp_Name);
                    cmd.Parameters.AddWithValue("@Emp_Last", parameter.Emp_Last);
                    cmd.Parameters.AddWithValue("@Address", parameter.Address);
                    cmd.Parameters.AddWithValue("@Mobile", parameter.Mobile);
                    cmd.ExecuteNonQuery();

                    stInst.Commit();
                    return "Employee Details Saved Successfully";
                }
                catch (Exception ex)
                {

                    stInst.Rollback();
                    return (string)ex.Message;
                }
                finally
                {
                    con.Close();
                }
            }
        }

        public async Task<string> UpdateEmployee(Employee parameter)
        {
            using (var conn = new SqlConnection(this.SqlConnection()))
            {
                conn.Open();
                SqlCommand cmd = conn.CreateCommand();
                SqlTransaction stInst;
                stInst = conn.BeginTransaction();
                cmd.Connection = conn;
                cmd.Transaction = stInst;

                try
                {
                    Employee testing = new Employee();
                    var selData = testing;
                    string AddedBy = "14629";
                    HistoryInsert historyInsert = new HistoryInsert(); // Commom Insert in Histroy table and Model Compaire
                    string changesTable = historyInsert.CombineAndInsertChanges(selData, parameter, "AspNetClaimMaster", parameter.Id, AddedBy, conn, stInst, cmd);


                    string sSqltext = "Usp_Crud_Operation";
                    cmd.CommandText = sSqltext;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@Action", "Update");
                    cmd.Parameters.AddWithValue("@Id", parameter.Id);
                    cmd.Parameters.AddWithValue("@Emp_Name", parameter.Emp_Name);
                    cmd.Parameters.AddWithValue("@Emp_Last", parameter.Emp_Last);
                    cmd.Parameters.AddWithValue("@Address", parameter.Address);
                    cmd.Parameters.AddWithValue("@Mobile", parameter.Mobile);
                    cmd.ExecuteNonQuery();

                    stInst.Commit();
                    return "Employee Details Updated Successfully";

                }
                catch (Exception ex)
                {
                    stInst.Rollback();
                    return ex.Message;
                }
                finally
                {
                    conn.Close();
                }

            }
        }

        public async Task<List<dynamic>> AnyListtoGet(int Id) 
        {
            List<dynamic> list = new List<dynamic>();
            using (var connection = new SqlConnection(this.SqlConnection()))
            {
                connection.Open();

                try
                {
                    string SqlText = "select * from tSCMstReq where TmpScId = "+Id+"";
                    SqlCommand cmd = new SqlCommand(SqlText, connection);
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout= 0;

                    DataTable dt = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            list.Add(dr);
                        }
                    }
                    return list;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
                finally
                {
                    connection.Close();
                }

            }
        }
    }
}
