using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.DataLayer
{
   public interface IEmployeesRepository
    {
        List<Employee> GetAll();
        IEnumerable<Employee> GetEmployeesByFilter(string parameter);
        Employee GetById(int id);
        bool InsertEmployees(Employee employees);
        bool UpdateEmployees(Employee employees);
        bool DeleteEmployees(Employee employees);
        bool DeleteEmployees(int ID);
    }
}
