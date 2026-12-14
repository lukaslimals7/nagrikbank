using NagarikBank.Models;
using NagarikBank.Models.Store;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NagarikBank.Interfaces
{
    public interface IAdminStoreBL
    {
        string GetIndexViewName();

        Task<List<PurcahseHistoryItemResp>> GetAllPurchases();
        Task<DataTableResp<StoreItem>> GetStoreItems();

        Task<bool> CreateStoreItem(StoreItem storeItem);

        Task<StoreItem> GetStoreItem(int id);
        Task<StoreItem> EditStoreItem(int id, StoreItem storeItem);

        Task<bool> DeleteStoreItem(StoreItem storeItem);
    }
}
