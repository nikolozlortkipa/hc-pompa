using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Configurations
{
    public class PumpTypePriceConfiguration : IEntityTypeConfiguration<PumpTypePrice>
    {
        public void Configure(EntityTypeBuilder<PumpTypePrice> builder)
        {
            builder.ToTable("PumpTypePrices").HasKey(x => x.Id);
            builder.HasIndex(x => x.IsStationary).IsUnique();
            builder.Property(x => x.DismantleAssemblePrice).HasPrecision(12, 2);
            builder.Property(x => x.AdditionalStandingPrice).HasPrecision(12, 2);
            builder.Property(x => x.IdlePrice).HasPrecision(12, 2);
            builder.Ignore(x => x.HasAnyPrice);

            // Starting rates. There is always exactly one row per side (unique on IsStationary), and
            // admins only update them, so the identity sequence is never used to insert another row.
            builder.HasData(
                new PumpTypePrice { Id = 1, IsStationary = true, DismantleAssemblePrice = 81.68m, AdditionalStandingPrice = 29.80m, IdlePrice = 81.68m },
                new PumpTypePrice { Id = 2, IsStationary = false, DismantleAssemblePrice = null, AdditionalStandingPrice = 55m, IdlePrice = 110m });
        }
    }
}
