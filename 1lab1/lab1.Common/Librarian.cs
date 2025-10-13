using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1.Common
{
    public class Librarian : Person
    {
        public string EmployeeId { get; set; }
        public string Department { get; set; }

        // Делегат
        public delegate void BookAddedHandler(Book book);

        // Подія
        public event BookAddedHandler? OnBookAdded;

        // Конструктор
        public Librarian(string name, int age, string employeeId, string department)
            : base(name, age)
        {
            EmployeeId = employeeId;
            Department = department;
        }

        public void AddBook(Book book)
        {
            Console.WriteLine($"{Name} added a new book: {book.Title}");
            OnBookAdded?.Invoke(book);
        }

        public override void Introduce()
        {
            Console.WriteLine($"I am librarian {Name}, working in {Department} department.");
        }
    }
}
