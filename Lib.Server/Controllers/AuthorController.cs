using AutoMapper;
using Lib.Server.Dtos;
using LIb.Core.Common;
using LIb.Core.Entities;
using LIb.Core.Extensions;
using LIb.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Lib.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IRepository<Author> _service;
        private readonly IMapper _mapper;

        public AuthorController(IRepository<Author> service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery]QueryParameters parameters)
        {

            var item = await _service.GetAllAsync(parameters);

            var result = _mapper.Map<List<AuthorDtoResponse>>(item);

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);

            if (item == null) return NotFound($"No existe un Autor con este id: {id}");

            var result = _mapper.Map<AuthorDtoResponse>(item);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAutor(AuthorDtoRequest dto)
        {
            var item = _mapper.Map<Author>(dto);

            await _service.AddAsync(item);
            var result = _mapper.Map<AuthorDtoResponse>(item);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuthor(int id, AuthorDtoRequest dto)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound($"No existe un Autor con este id: {id}");

            _mapper.Map(dto, item);

            await _service.UpdateAsync(item);

            var result = _mapper.Map<AuthorDtoResponse>(item);

            return Ok(result);


        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound($"No existe un Autor con este id: {id}");

            await _service.DeleteAsync(id);

            return Ok("Eliminado correctamente");

        }


    }
}
