using Dal.Interfaces;
using Data;
using Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dal.Repositories
{
    public class PumpTypePriceRepository(ProjectContext context) : IPumpTypePriceRepository
    {
        private const string PendingStatus = "Pending";

        public Task<List<PumpTypePrice>> GetAllAsync()
        {
            return context.PumpTypePrices.AsNoTracking().ToListAsync();
        }

        public Task<PumpTypePrice?> GetAsync(bool isStationary)
        {
            return context.PumpTypePrices.AsNoTracking().FirstOrDefaultAsync(x => x.IsStationary == isStationary);
        }

        public async Task<int> SaveAndRepriceAsync(bool isStationary, decimal? dismantleAssemblePrice, decimal? additionalStandingPrice, decimal? idlePrice)
        {
            await using var transaction = await context.Database.BeginTransactionAsync();

            var rates = await context.PumpTypePrices.FirstOrDefaultAsync(x => x.IsStationary == isStationary);
            if (rates == null)
            {
                rates = new PumpTypePrice { IsStationary = isStationary };
                context.PumpTypePrices.Add(rates);
            }

            rates.DismantleAssemblePrice = dismantleAssemblePrice;
            rates.AdditionalStandingPrice = additionalStandingPrice;
            rates.IdlePrice = idlePrice;
            await context.SaveChangesAsync();

            // Reports store the plate number as text, not a foreign key.
            var plateNumbers = await context.Plates
                .Where(x => x.IsStationary == isStationary)
                .Select(x => x.Number.ToUpper())
                .ToListAsync();

            var repriced = await PumpOperationPricing.RepriceAsync(
                context.PumpOperations.Where(p =>
                    plateNumbers.Contains(p.PlateNumber.ToUpper())
                    && (p.ReviewStatus == PendingStatus || p.Price == null)),
                rates);

            await transaction.CommitAsync();
            return repriced;
        }
    }
}
