namespace Data.Entities
{
    /// <summary>
    /// Rate card for one of the two pump types: stationary or not (Plate.IsStationary).
    /// A null rate is not set (counts as 0 when another rate is).
    /// </summary>
    public class PumpTypePrice
    {
        public int Id { get; set; }
        public bool IsStationary { get; set; }
        /// <summary>Per dismantle/assembly (stationary pumps).</summary>
        public decimal? DismantleAssemblePrice { get; set; }
        /// <summary>Per additional standing (relocation).</summary>
        public decimal? AdditionalStandingPrice { get; set; }
        /// <summary>For an idle operation.</summary>
        public decimal? IdlePrice { get; set; }

        public bool HasAnyPrice => DismantleAssemblePrice != null || AdditionalStandingPrice != null || IdlePrice != null;

        /// <summary>
        /// Counts × rates; null when no rate is set. Keep in step with
        /// <c>PumpOperationPricing.RepriceAsync</c>, which runs the same formula in SQL.
        /// </summary>
        public decimal? PriceFor(PumpOperation operation)
        {
            if (!HasAnyPrice) return null;

            return operation.DismantleAssemble * (DismantleAssemblePrice ?? 0m)
                + operation.AdditionalStanding * (AdditionalStandingPrice ?? 0m)
                + (operation.IsIdle ? IdlePrice ?? 0m : 0m);
        }
    }
}
