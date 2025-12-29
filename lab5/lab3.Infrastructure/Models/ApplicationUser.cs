using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace lab3.Infrastructure.Models
{
   
    public class ApplicationUser : IdentityUser
    {
      
        public string FullName { get; set; } = null!;
    }
}

