using DAL;
using Shared;
using System.Data;

namespace BLL
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public void AddEmployee(string fullName, string gender, string phoneNumber, string email, string homeAddress,
                                 DateTime dateOfBirth, string bsn, string emergencyContactName, string emergencyContactPhoneNumber,
                                 string emergencyContactRelationship, int roleId, string imagePath)
        {
            _employeeRepository.AddEmployee(fullName, gender, phoneNumber, email, homeAddress, dateOfBirth, bsn,
                                             emergencyContactName, emergencyContactPhoneNumber, emergencyContactRelationship, roleId, imagePath);
        }

        public DataTable LoadEmployees()
        {
            return _employeeRepository.LoadEmployees();
        }

        public void DeleteEmployee(int employeeId)
        {
            _employeeRepository.DeleteEmployee(employeeId);
        }

        public Employee GetEmployeeById(int employeeId)
        {
            return _employeeRepository.GetEmployeeById(employeeId);
        }
        public DataTable GetEmployeeData()
        { return _employeeRepository.GetEmployeeData(); }
    }
}
