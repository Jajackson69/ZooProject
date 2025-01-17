using DAL;
using Shared;
using System.Data;
using System.Reflection;

namespace BLL
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public int GetTotalEmployees()
        {
            return _employeeRepository.GetTotalEmployees();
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

        public void UpdateEmployee(int employeeId, string fullName, string gender, string phoneNumber, string email, string homeAddress,
                            DateTime dateOfBirth, string bsn, string emergencyContactName,
                            string emergencyContactPhoneNumber, string emergencyContactRelationship, int roleId)
        {
            _employeeRepository.UpdateEmployee(employeeId, fullName, gender, phoneNumber, email, homeAddress, dateOfBirth, bsn, emergencyContactName, emergencyContactPhoneNumber, emergencyContactRelationship, roleId);
        }

        public void UpdateDeletedEmployee(int employeeId, string fullName, string gender, string phoneNumber, string email,
                                  string homeAddress, DateTime dateOfBirth, string bsn, string emergencyContactName,
                                  string emergencyContactPhoneNumber, string emergencyContactRelationship, int roleId)
        {
            _employeeRepository.UpdateDeletedEmployee(employeeId, fullName, gender, phoneNumber, email, homeAddress, dateOfBirth, bsn, emergencyContactName, emergencyContactPhoneNumber, emergencyContactRelationship, roleId);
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
        public void UpdateEmployeeProfileImage(int employeeId, string profileImagePath)
        { _employeeRepository.UpdateEmployeeProfileImage(employeeId, profileImagePath); }
        public void UpdateDeletedEmployeeProfileImage(int employeeId, string profileImagePath)
        { _employeeRepository.UpdateDeletedEmployeeProfileImage(employeeId, profileImagePath); }
    }
}
