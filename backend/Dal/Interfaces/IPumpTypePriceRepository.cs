using Data.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dal.Interfaces
{
    public interface IPumpTypePriceRepository
    {
        Task<List<PumpTypePrice>> GetAllAsync();
        Task<PumpTypePrice?> GetAsync(bool isStationary);

        /// <summary>
        /// Creates or updates the rates for stationary (or non-stationary) pumps and, in the same transaction,
        /// reprices reports of those pumps that are pending or not priced yet. Accepted/rejected reports keep
        /// their price. Returns how many reports were repriced.
        /// </summary>
        Task<int> SaveAndRepriceAsync(bool isStationary, decimal? dismantleAssemblePrice, decimal? additionalStandingPrice, decimal? idlePrice);
    }
}
