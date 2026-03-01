using Blocks.EntityFramework.EntityConfigurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Submission.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Submission.Persistence.EntityConfigurations
{
    public class PersonEntityConfiguration : EntityConfiguration<Person>
    {
        public override void Configure(EntityTypeBuilder<Person> builder)
        {
            base.Configure(builder);

            builder.HasIndex(e => e.UserId).IsUnique();
            builder.HasDiscriminator(e => e.TypeDiscriminator)
                .HasValue<Person>(nameof(Person))
                .HasValue<Author>(nameof(Author));

            builder.Property(e => e.FirstName).HasMaxLength(64).IsRequired();
            builder.Property(e => e.LastName).HasMaxLength(64).IsRequired();
            builder.Property(e => e.Title).HasMaxLength(64).IsRequired();
            builder.Property(e => e.Affiliation).HasMaxLength(512).IsRequired()
            .HasComment("Institution or organization they are associated with when they conduct their research.");
            builder.Property(e => e.UserId).IsRequired(false);
            builder.ComplexProperty(
                o => o.EmailAddress, builder =>
                {
                    builder.Property(n => n.Value)
                        .HasColumnName(builder.Metadata.PropertyInfo!.Name)
                        .HasMaxLength(64)
                        .UseCollation("SQL_Latin1_General_CP1_CI_AS"); // case insensitive for comparation
                });
        }
    }
}
