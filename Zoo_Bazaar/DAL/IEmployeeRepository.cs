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
        void UpdateEmployeeProfileImage(int employeeId, string profileImagePath);
        void UpdateDeletedEmployeeProfileImage(int employeeId, string profileImagePath);
        void UpdateEmployee(int employeeId, string fullName, string gender, string phoneNumber, string email, string homeAddress,
                            DateTime dateOfBirth, string bsn, string emergencyContactName,
                            string emergencyContactPhoneNumber, string emergencyContactRelationship, int roleId);
        void UpdateDeletedEmployee(int employeeId, string fullName, string gender, string phoneNumber, string email,
                                  string homeAddress, DateTime dateOfBirth, string bsn, string emergencyContactName,
                                  string emergencyContactPhoneNumber, string emergencyContactRelationship, int roleId);
        void DeleteEmployee(int employeeId, string deletionReason);
        Employee GetEmployeeById(int employeeId);
        DataTable GetEmployeeData();

        int GetTotalEmployees();
    }
}
