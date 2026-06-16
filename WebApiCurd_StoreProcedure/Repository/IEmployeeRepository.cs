using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Respository
{
    public interface IEmployeeRepository
    {
        public Task<List<Employee>> GetEmployee();

        public Task<string> InsertEmployee(Employee parameter);

        public Task<string> UpdateEmployee(Employee parameter);

        public Task<string> DeleteEmployee(int Id);
    }
}
