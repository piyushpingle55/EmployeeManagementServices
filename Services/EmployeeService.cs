using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;
using EmployeeManagemntSystem.Data;


namespace EmployeeManagemntSystem.Services
{
  public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Employee> AddEmployeeAsync(Employee employee)
        {
            try
            {
                _context.Employee.Add(employee);
                 await _context.SaveChangesAsync();
                 return employee;
            }
            catch (Exception ex)
            {

                // Log the exception (you can use a logging framework like Serilog, NLog, etc.)
                Console.WriteLine($"Error adding employee: {ex.Message}");
                throw ex; // Rethrow the exception to be handled by the controller
            }
        }
    }
}