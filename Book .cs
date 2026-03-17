using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba6OlegPP
{
    internal class Book
    {
        public String title = "Неизвестно";
        public int pages;

        public string GetInfo()
        {
            return $"Книга: «{title}», страниц: {pages}";
        }
    }
}
