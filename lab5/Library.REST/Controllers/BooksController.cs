using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using lab1.Common;
using lab3.Infrastructure.Models;
using lab3.Infrastructure;
using Library.REST.Models;

namespace Library.REST.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BooksController : ControllerBase
    {
        private readonly ICrudServiceAsync<BookModel> _service;

        public BooksController(ICrudServiceAsync<BookModel> service)
        {
            _service = service;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetAll()
        {
            var books = await _service.ReadAllAsync();
            return Ok(books.Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Year = b.Year
            }));
        }

       
        [HttpGet("{id:int}")]
        public async Task<ActionResult<BookDto>> Get(int id)
        {
            var book = (await _service.ReadAllAsync()).FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound();
            return Ok(new BookDto { Id = book.Id, Title = book.Title, Author = book.Author, Year = book.Year });
        }

        // 3. POST: api/books (Тільки Бібліотекар або Адмін) - ЦЕЙ МЕТОД ПОВЕРНУТО
        [Authorize(Roles = "Librarian,Admin")]
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateBookDto dto)
        {
            var book = new BookModel
            {
                Title = dto.Title,
                Author = dto.Author,
                Year = dto.Year
            };
            await _service.CreateAsync(book);
            return CreatedAtAction(nameof(Get), new { id = book.Id }, book);
        }

        
        [Authorize]
        [HttpPost("{id:int}/loan")]
        public async Task<ActionResult> CreateLoan(int id)
        {
            var book = (await _service.ReadAllAsync()).FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound("Book not found");

            // Тут логіка створення запису в LoanModel
            return Ok(new { Message = $"Книгу '{book.Title}' успішно заброньовано." });
        }

       
        [Authorize(Roles = "Librarian,Admin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update(int id, [FromBody] CreateBookDto dto)
        {
            var book = (await _service.ReadAllAsync()).FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound();

            book.Title = dto.Title;
            book.Author = dto.Author;
            book.Year = dto.Year;

            await _service.UpdateAsync(book);
            return NoContent();
        }

        
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var book = (await _service.ReadAllAsync()).FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound();

            await _service.RemoveAsync(book);
            return NoContent();
        }
    }
}