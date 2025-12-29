using lab3.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3.Infrastructure.Models
{
    public abstract class PersonModel
    {
        public int Id { get; set; }   // EF primary key
        public string Name { get; set; } = null!;
        public int Age { get; set; }
    }
}