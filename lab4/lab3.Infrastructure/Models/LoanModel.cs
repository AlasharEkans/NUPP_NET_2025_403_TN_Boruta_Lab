using lab3.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3.Infrastructure.Models
{
    public class LoanModel
    {
        public int Id { get; set; }

        public int MemberId { get; set; }
        public MemberModel Member { get; set; } = null!;

        public int BookId { get; set; }
        public BookModel Book { get; set; } = null!;

        public DateTime LoanDate { get; set; }
    }
}

