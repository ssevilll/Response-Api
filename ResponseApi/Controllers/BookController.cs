using Microsoft.AspNetCore.Mvc;
using ResponseApi.Helpers;
using ResponseApi.Models;

namespace ResponseApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private static readonly List<Book> Books = new()
        {
            new Book { Id = 1, Title = "Clean Code", Author = "Robert C. Martin", PublicationYear = 2008 },
            new Book { Id = 2, Title = "The Pragmatic Programmer", Author = "Andrew Hunt", PublicationYear = 1999 },
            new Book { Id = 3, Title = "Design Patterns", Author = "Erich Gamma", PublicationYear = 1994 }
        };

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(ResponseModelHelper.CreateSuccessResponse(Books));
            //throw new Exception("Simulated exception for testing global error handling.");
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var book = Books.FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return NotFound(
                    ResponseModelHelper.CreateNotFoundResponse<Book>(
                        $"Book with Id {id} was not found."
                    ));
            }

            return Ok(ResponseModelHelper.CreateSuccessResponse(book));
        }

        [HttpPost]
        public IActionResult Create(Book book)
        {
            if (book == null)
            {
                return BadRequest(
                    ResponseModelHelper.CreateBadRequestResponse<Book>(
                        "Book payload is required."
                    ));
            }

            var existingBook = Books.FirstOrDefault(b =>
                b.Title.Equals(book.Title, StringComparison.OrdinalIgnoreCase));

            if (existingBook != null)
            {
                return Conflict(
                    ResponseModelHelper.CreateConflictResponse<Book>(
                        $"A book with title '{book.Title}' already exists."
                    ));
            }

            book.Id = Books.Any() ? Books.Max(b => b.Id) + 1 : 1;

            Books.Add(book);

            return CreatedAtAction(
                nameof(GetById),
                new { id = book.Id },
                ResponseModelHelper.CreateSuccessResponse(book));
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Book updatedBook)
        {
            if (updatedBook == null)
            {
                return BadRequest(
                    ResponseModelHelper.CreateBadRequestResponse<Book>(
                        "Book payload is required."
                    ));
            }

            var book = Books.FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return NotFound(
                    ResponseModelHelper.CreateNotFoundResponse<Book>(
                        $"Book with Id {id} was not found."
                    ));
            }

            var duplicateBook = Books.FirstOrDefault(b =>
                b.Id != id &&
                b.Title.Equals(updatedBook.Title, StringComparison.OrdinalIgnoreCase));

            if (duplicateBook != null)
            {
                return Conflict(
                    ResponseModelHelper.CreateConflictResponse<Book>(
                        $"A book with title '{updatedBook.Title}' already exists."
                    ));
            }

            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.PublicationYear = updatedBook.PublicationYear;

            return Ok(ResponseModelHelper.CreateSuccessResponse(book));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var book = Books.FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return NotFound(
                    ResponseModelHelper.CreateNotFoundResponse<Book>(
                        $"Book with Id {id} was not found."
                    ));
            }

            Books.Remove(book);

            return Ok(ResponseModelHelper.CreateSuccessResponse(book));
        }
    }
}