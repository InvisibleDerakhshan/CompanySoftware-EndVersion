using Accounting.ViewModels.Customers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.DataLayer
{
  public  interface ICustomerRepository
    {
        List<Customer> GetAll();
        IEnumerable<Customer> GetCustomersByFilter(string parameter);
        List<ListCustomerViewModel> GetNAmeCustomers(string filter = "");
        Customer GetById(int id);
        bool InsertCustomers(Customer employees);
        bool UpdateCustomers(Customer employees);
        bool DeleteCustomers(Customer employees);
        bool DeleteCustomers(int ID);
        string GetCustomerNameById(int customerId);
        int GetCustomerIdByNAme(string name);
        bool AddUser(Login user);
    }
}
