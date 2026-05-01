using HRMS.Models;
using HRMS.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HRMS.Services
{
    public class EmployeeService
    {
        private readonly IEmployeeRepository _repo;

        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Employee>> GetAllEmployees()
        {
            return await _repo.GetAll();
        }

        public async Task<Employee> GetEmployeeById(int id)
        {
            return await _repo.GetById(id);
        }

        public async Task<Employee> CreateEmployee(Employee employee)
        {
            employee.CreatedAt = DateTime.Now;
            return await _repo.Add(employee);
        }

        public async Task<Employee> UpdateEmployee(Employee employee)
        {
            return await _repo.Update(employee);
        }

        public async Task<bool> DeleteEmployee(int id)
        {
            return await _repo.Delete(id);
        }
    }
}