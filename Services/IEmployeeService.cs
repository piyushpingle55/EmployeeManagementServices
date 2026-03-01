using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Services
{
    public interface IEmployeeService
    {
        Task<Employee> AddEmployeeAsync(Employee employee);
    }
}