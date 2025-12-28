using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1.Common
{
    public class Member : Person
    {
        public string MembershipNumber { get; set; }
        public DateTime JoinedDate { get; set; }

        public Member(string name, int age, string membershipNumber)
            : base(name, age)
        {
            MembershipNumber = membershipNumber;
            JoinedDate = DateTime.Now;
        }

        public void BorrowBook(Book book)
        {
            Console.WriteLine($"{Name} borrowed '{book.Title}'");
        }
    }
}