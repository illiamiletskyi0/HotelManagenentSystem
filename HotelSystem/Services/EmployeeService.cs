using System;
using System.Collections.Generic;
using System.Text;
using Repositories;
using Data.Models;
using Services.DTOs;

namespace Services
{
    public class EmployeeService
    {
        private readonly EmployeeRepository _employeeRepository = new EmployeeRepository();
        public EmployeeService()
        {
        }
        public void Add(EmployeeDto employee)
        {
            _employeeRepository.Add(new Employee()
            {
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                Position = employee.Position
            });
        }
        public void Update(EmployeeDto employee)
        {
            _employeeRepository.Update(new Employee()
            {
                Id = employee.Id.Value,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                Position = employee.Position,
                Status = employee.Status,
                HireDate = employee.HireDate
            });
        }
        public IEnumerable<EmployeeDto> GetAll()
        {
            var employees = _employeeRepository.GetAll();
            return employees.Select(employee => new EmployeeDto()
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                Position = employee.Position,
                Status = employee.Status,
                HireDate = employee.HireDate
            });
        }
        public void Delete(int id)
        {
            _employeeRepository.Delete(id);
        }
    }
}
