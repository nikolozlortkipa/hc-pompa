using Dal.Interfaces;
using Service.DTOs;
using Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Service.Services
{
    public class PumpTypePriceService(
        IPumpTypePriceRepository repository,
        IPlateRepository plateRepository) : IPumpTypePriceService
    {
        private const decimal MaxPrice = 1_000_000m;

        public async Task<IEnumerable<PumpTypePriceDTO>> GetAllAsync()
        {
            var rates = await repository.GetAllAsync();
            var plates = (await plateRepository.GetAllAsync()).ToList();

            return new[] { true, false }.Select(isStationary =>
            {
                var rate = rates.FirstOrDefault(x => x.IsStationary == isStationary);
                return new PumpTypePriceDTO
                {
                    IsStationary = isStationary,
                    DismantleAssemblePrice = rate?.DismantleAssemblePrice,
                    AdditionalStandingPrice = rate?.AdditionalStandingPrice,
                    IdlePrice = rate?.IdlePrice,
                    Plates = plates
                        .Where(p => p.IsStationary == isStationary)
                        .Select(p => p.Number)
                        .OrderBy(n => n, StringComparer.Ordinal)
                        .ToList()
                };
            }).ToList();
        }

        public async Task<PumpTypePriceUpdateResultDTO> UpdateAsync(UpdatePumpTypePriceDTO dto)
        {
            // Only stationary pumps have dismantle/assembly (it is zeroed on the others).
            var dismantle = dto.IsStationary ? Normalize(dto.DismantleAssemblePrice) : null;
            var standing = Normalize(dto.AdditionalStandingPrice);
            var idle = Normalize(dto.IdlePrice);

            var repriced = await repository.SaveAndRepriceAsync(dto.IsStationary, dismantle, standing, idle);
            var price = (await GetAllAsync()).First(x => x.IsStationary == dto.IsStationary);

            return new PumpTypePriceUpdateResultDTO { Price = price, RepricedReports = repriced };
        }

        private static decimal? Normalize(decimal? value)
        {
            if (value == null) return null;
            if (value < 0 || value > MaxPrice)
            {
                throw new ArgumentException("Price must be between 0 and 1,000,000");
            }

            return Math.Round(value.Value, 2, MidpointRounding.AwayFromZero);
        }
    }
}
