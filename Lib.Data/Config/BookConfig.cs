using LIb.Core.Entities;
using LIb.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lib.Data.Config
{
    public class BookConfig : BaseEntityConfig<Book>
    {
        public BookConfig() : base("Libros")
        {

        }

        public override void Configure(EntityTypeBuilder<Book> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("Titulo");

            builder.Property(x => x.Description)
                .HasMaxLength(100)
                .HasColumnName("Descripcion");

            builder.Property(x => x.Year)
                .IsRequired()
                .HasColumnType("int")
                .HasColumnName("Año_Publicacion");

            builder.Property(x => x.Genre)
                .IsRequired()
                .HasColumnType("int")
                //.HasConversion<string>()
                .HasColumnName("Genero_Literario");

            builder.Property(x => x.AuthorId)
                .IsRequired()
                .HasColumnName("Id_Autor");

            builder.HasOne(x => x.Author)
                .WithMany(x => x.Books)
                .HasForeignKey(x => x.AuthorId);


        }
    }
}
