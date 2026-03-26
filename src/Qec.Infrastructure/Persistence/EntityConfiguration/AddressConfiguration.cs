using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
  public void Configure(EntityTypeBuilder<Address> builder)
  {
    builder.HasKey(t => t.Id);
  }
}