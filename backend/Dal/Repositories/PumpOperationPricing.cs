using Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Dal.Repositories
{
    internal static class PumpOperationPricing
    {
        /// <summary>
        /// Sets the price of every operation in <paramref name="operations"/> from <paramref name="rates"/>
        /// in one UPDATE (same formula as <see cref="PumpTypePrice.PriceFor"/>); no rates clears the price.
        /// </summary>
        public static Task<int> RepriceAsync(IQueryable<PumpOperation> operations, PumpTypePrice? rates)
        {
            if (rates == null || !rates.HasAnyPrice)
            {
                return operations
                    .Where(p => p.Price != null)
                    .ExecuteUpdateAsync(s => s.SetProperty(p => p.Price, (decimal?)null));
            }

            var dismantle = rates.DismantleAssemblePrice ?? 0m;
            var standing = rates.AdditionalStandingPrice ?? 0m;
            var idle = rates.IdlePrice ?? 0m;

            return operations.ExecuteUpdateAsync(s => s.SetProperty(
                p => p.Price,
                p => (decimal?)(p.DismantleAssemble * dismantle
                    + p.AdditionalStanding * standing
                    + (p.IsIdle ? idle : 0m))));
        }
    }
}
