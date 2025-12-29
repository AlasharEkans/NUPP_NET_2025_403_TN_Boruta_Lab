using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1.Common
{
    // Метод розширення
    public static class BookExtensions
    {
        public static string GetShortInfo(this Book book)
        {
            return $"{book.Title} ({book.Year})";
        }
    }
}
