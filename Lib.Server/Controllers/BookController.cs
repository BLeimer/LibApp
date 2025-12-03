using AutoMapper;
using Lib.Server.Dtos;
using LIb.Core.Common;
using LIb.Core.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Lib.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IRepository<Book> _service;
        private readonly IMapper _mapper;

        public BookController(IRepository<Book> service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var item = await _service.GetAllAsync();

            var result = _mapper.Map<List<BookDtoResponse>>(item);

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound($"No existe un libro con este id: {id}");

            var result = _mapper.Map<BookDtoResponse>(item);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBook(BookDtoRequest dto)
        {
            var item = _mapper.Map<Book>(dto);

            await _service.AddAsync(item);
            var result = _mapper.Map<BookDtoResponse>(item);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, BookDtoRequest dto)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound($"No existe un libro con este id: {id}");

            _mapper.Map(dto, item);

            await _service.UpdateAsync(item);

            var result = _mapper.Map<BookDtoResponse>(item);

            return Ok(result);

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound($"No existe un libro con este id: {id}");

            await _service.DeleteAsync(id);

            return Ok("Eliminado correctamente");
        }
    }
}
