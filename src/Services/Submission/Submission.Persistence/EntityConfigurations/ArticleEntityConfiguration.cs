using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Blocks.EntityFramework;
using Blocks.EntityFramework.EntityConfigurations;
using Submission.Domain.Entities;

namespace Submission.Persistence.EntityConfigurations
{
    internal class ArticleEntityConfiguration : EntityConfiguration<Article>
    {
        public override void Configure(EntityTypeBuilder<Article> builder)
        {
            base.Configure(builder);

            builder.Property(e => e.Title).IsRequired().HasMaxLength(256);
            builder.Property(e => e.Scope).IsRequired().HasMaxLength(2048);

            builder.Property(e => e.Stage).HasEnumConversion();
            builder.Property(e => e.Type).HasEnumConversion();
            
            builder.HasOne(e => e.Journal)
                .WithMany(j => j.Articles)
                .HasForeignKey(e => e.JournalId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
