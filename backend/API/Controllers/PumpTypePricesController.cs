using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.DTOs;
using Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace API.Controllers
{
    /// <summary>Rates for stationary and non-stationary pumps; a report's price is its counts × those rates.</summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class PumpTypePricesController(IPumpTypePriceService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PumpTypePriceDTO>>> GetAll()
        {
            return Ok(await service.GetAllAsync());
        }

        [HttpPut]
        public async Task<ActionResult<PumpTypePriceUpdateResultDTO>> Update(UpdatePumpTypePriceDTO dto)
        {
            try
            {
                return Ok(await service.UpdateAsync(dto));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
