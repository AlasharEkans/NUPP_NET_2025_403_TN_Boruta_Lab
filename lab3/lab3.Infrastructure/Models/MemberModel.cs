using lab3.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3.Infrastructure.Models
{
    public class MemberModel : PersonModel
    {
        public string MembershipNumber { get; set; } = null!;

        // 1-to-many
        public ICollection<LoanModel> Loans { get; set; } = new List<LoanModel>();
    }
}