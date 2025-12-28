using lab3.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3.Infrastructure.Models
{
    public class LibrarianModel : PersonModel
    {
        public string EmployeeCode { get; set; } = null!;
    }
}

