using Shared;
using System.Data;

namespace DAL
{
    public interface IEmployeeRepository
    {
        void AddEmployee(string fullName, string gender, string phoneNumber, string email, string homeAddress,
                         DateTime dateOfBirth, string bsn, string emergencyContactName, string emergencyContactPhoneNumber,
                         string emergencyContactRelationship, int roleId, string imagePath);

        DataTable LoadEmployees();
        DataTable LoadDeletedEmployees();
        void UpdateEmployee(int employeeId, string phonenumber, string email);
        void UpdateDeletedEmployee(int employeeId, string phonenumber, string email);
        void DeleteEmployee(int employeeId, string deletionReason);
        Employee GetEmployeeById(int employeeId);
        DataTable GetEmployeeData();
    }
}
