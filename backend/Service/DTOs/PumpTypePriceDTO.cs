using System.Collections.Generic;

namespace Service.DTOs
{
    /// <summary>Rates for stationary or non-stationary pumps (null rate = not set).</summary>
    public class PumpTypePriceDTO
    {
        public bool IsStationary { get; set; }
        public decimal? DismantleAssemblePrice { get; set; }
        public decimal? AdditionalStandingPrice { get; set; }
        public decimal? IdlePrice { get; set; }
        /// <summary>Plate numbers the rates apply to.</summary>
        public List<string> Plates { get; set; } = new();
    }

    public class UpdatePumpTypePriceDTO
    {
        public bool IsStationary { get; set; }
        public decimal? DismantleAssemblePrice { get; set; }
        public decimal? AdditionalStandingPrice { get; set; }
        public decimal? IdlePrice { get; set; }
    }

    public class PumpTypePriceUpdateResultDTO
    {
        public PumpTypePriceDTO Price { get; set; } = null!;
        /// <summary>Reports whose price was recalculated (pending ones, and ones not priced yet).</summary>
        public int RepricedReports { get; set; }
    }
}
