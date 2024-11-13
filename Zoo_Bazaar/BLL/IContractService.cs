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
    }
}
