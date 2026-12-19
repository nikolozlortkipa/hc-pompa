using Service.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Service.Interfaces
{
    public interface IPumpTypePriceService
    {
        /// <summary>Always two entries: stationary first, then non-stationary.</summary>
        Task<IEnumerable<PumpTypePriceDTO>> GetAllAsync();

        /// <summary>Sets the rates and reprices the matching pending and not-yet-priced reports.</summary>
        Task<PumpTypePriceUpdateResultDTO> UpdateAsync(UpdatePumpTypePriceDTO dto);
    }
}
