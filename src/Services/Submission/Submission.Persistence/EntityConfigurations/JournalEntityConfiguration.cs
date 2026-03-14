
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Blocks.EntityFramework.EntityConfigurations;
using Submission.Domain.Entities;

namespace Submission.Persistence.EntityConfigurations
{
    public class JournalEntityConfiguration : EntityConfiguration<Journal>
    {
        public override void Configure(EntityTypeBuilder<Journal> builder)
        {
            base.Configure(builder);

            builder.Property(e => e.Name).IsRequired().HasMaxLength(64);
            builder.Property(e => e.Abbreviation).IsRequired().HasMaxLength(64);
        }
    }
}
