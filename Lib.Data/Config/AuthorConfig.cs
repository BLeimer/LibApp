using LIb.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lib.Data.Config
{
    public class AuthorConfig : BaseEntityConfig<Author>
    {
        public AuthorConfig() : base("Autores")
        {
        }

        public override void Configure(EntityTypeBuilder<Author> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Name)
                .IsRequired() // Es requerido
                .HasColumnType("varchar(200)") // Maximo de caracteres
                .HasColumnName("Nombre"); // Nombre de la tabla

            builder.Property(x => x.Nationality)
                .IsRequired() // Es requerido
                .HasColumnType("varchar(200)") // Maximo de caracteres
                .HasColumnName("Nacionalidad"); // 
        }
    }
}
