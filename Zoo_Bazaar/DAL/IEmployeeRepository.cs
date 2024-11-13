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
        void DeleteEmployee(int employeeId);
        Employee GetEmployeeById(int employeeId);
        DataTable GetEmployeeData();
    }
}
