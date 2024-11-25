using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public interface IContractRepository
    {
        DataTable GetContractData();
        bool ContractExists(int employeeID);
        void AddContract(int employeeID, string fullName, string position, int salary, DateTime startDate, DateTime endDate, string contractType);
        void TerminateContract(int employeeId, string position, string contractType, string terminationReason);
        void InsertContract(int employeeId, string fullName, string position, int salary, DateTime startDate, DateTime endDate, string contractType);
        void UpdateContract(int employeeId, string fullName, string position, int salary, DateTime startDate, DateTime endDate, string contractType);
    }
}