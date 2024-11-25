using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class ContractService : IContractService
    {
        private readonly IContractRepository _contractRepository;
        public ContractService(IContractRepository contractRepository)
        {
            _contractRepository = contractRepository;
        }
        public DataTable GetContractData()
        {
            return _contractRepository.GetContractData();
        }
        public void UpdateContract(int employeeId, string fullName, string position, int salary, DateTime startDate, DateTime endDate, string contractType)
        {
            _contractRepository.UpdateContract(employeeId, fullName, position, salary, startDate, endDate, contractType);
        }

        public void InsertContract(int employeeId, string fullName, string position, int salary, DateTime startDate, DateTime endDate, string contractType)
        {
            _contractRepository.InsertContract(employeeId, fullName, position, salary, startDate, endDate, contractType);
        }

        public void TerminateContract(int employeeId, string position, string contractType, string terminationReason)
        {
            _contractRepository.TerminateContract(employeeId, position, contractType, terminationReason);
        }

        public bool ContractExists(int employeeID)
        {
            return _contractRepository.ContractExists(employeeID);
        }

        public void AddContract(int employeeID, string fullName, string position, int salary, DateTime startDate, DateTime endDate, string contractType)
        {
            _contractRepository.AddContract(employeeID, fullName, position, salary, startDate, endDate, contractType);
        }
    }
}