using lab3.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3.Infrastructure.Models
{
    public class BookModel
    {
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Author { get; set; } = null!;
    public int Year { get; set; }


    // 1-to-many
    public ICollection<LoanModel> Loans { get; set; } = new List<LoanModel>();
}
}
