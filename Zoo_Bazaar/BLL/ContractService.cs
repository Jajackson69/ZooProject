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
    }
}
