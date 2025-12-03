using LIb.Core.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lib.Data.Config
{
    public class BaseEntityConfig<TEntity> : IEntityTypeConfiguration<TEntity> where TEntity : BaseEntity
    {
        private readonly string _tableName;


        public BaseEntityConfig(string tableName) 
        {
            _tableName = tableName;
        }
        public virtual void Configure(EntityTypeBuilder<TEntity> builder)
        {
            if (!string.IsNullOrEmpty(_tableName))
                builder.Metadata.SetTableName(_tableName);

            builder.Property(e => e.Id).ValueGeneratedOnAdd();

            builder.HasKey(e => e.Id);
   
            builder.Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
            
            builder.Property(e => e.LastUpdatedAt)
                .HasConversion(v => v, v => v != null ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : null);

            builder.Property(e => e.DeletedAt)
                .HasConversion(v => v, v => v != null ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : null);

            builder.Property(e => e.IsDeleted).HasDefaultValue(false);

            builder.HasQueryFilter(e => !e.IsDeleted);
        }
    }
}
