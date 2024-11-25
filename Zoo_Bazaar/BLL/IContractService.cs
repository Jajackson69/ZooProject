using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Shared;
namespace BLL
{
    public interface IContractService
    {
        DataTable GetContractData();
        bool ContractExists(int employeeID);
        void AddContract(int employeeID, string fullName, string position, int salary, DateTime startDate, DateTime endDate, string contractType);
        void InsertContract(int employeeId, string fullName, string position, int salary, DateTime startDate, DateTime endDate, string contractType);
        void TerminateContract(int employeeId, string position, string contractType, string terminationReason);

        void UpdateContract(int employeeId, string fullName, string position, int salary, DateTime startDate, DateTime endDate, string contractType);

    }
}