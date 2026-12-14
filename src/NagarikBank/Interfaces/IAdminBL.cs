using NagarikBank.Models;
using NagarikBank.Models.Transaction;
using NagarikBank.Models.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NagarikBank.Interfaces
{
    public interface IAdminBL
    {
        string GetIndexViewName();
        string GetSystemInfo();
        
        DataTableResp<TransactionResp> GetTransactions();
        DataTableResp<AdminUserInfoResp> GetUsers();
    }
}
