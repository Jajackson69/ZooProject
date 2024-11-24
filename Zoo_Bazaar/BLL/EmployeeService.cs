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
        public DataTable LoadDeletedEmployees()
        { 
            return _employeeRepository.LoadDeletedEmployees();
        }

        public void UpdateEmployee(int employeeId, string phonenumber, string email)
        {
            _employeeRepository.UpdateEmployee(employeeId, phonenumber, email);
        }

        public void UpdateDeletedEmployee(int employeeId, string phonenumber, string email)
        {
            _employeeRepository.UpdateDeletedEmployee(employeeId,phonenumber,email);
        }
        public void DeleteEmployee(int employeeId, string deletionReason)
        {
            _employeeRepository.DeleteEmployee(employeeId, deletionReason);
        }

        public Employee GetEmployeeById(int employeeId)
        {
            return _employeeRepository.GetEmployeeById(employeeId);
        }
        public DataTable GetEmployeeData()
        { return _employeeRepository.GetEmployeeData(); }
    }
}
