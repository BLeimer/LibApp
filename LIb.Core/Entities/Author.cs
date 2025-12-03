using LIb.Core.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIb.Core.Entities
{
    public class Author : BaseEntity
    {
        /// <summary>
        /// Nombre del autor
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Nacionalidad del autor
        /// </summary>
        public string Nationality { get; set; }

        /// <summary>
        /// Lista de libros del autor
        /// </summary>
        public List<Book> Books { get; set; } = new();
    }
}
