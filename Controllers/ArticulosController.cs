using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using tp2_BackEnd.Dtos;
using tp2_BackEnd.Modelos;
using tp2_BackEnd.Repositories;

namespace TuProyecto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArticulosController : ControllerBase
    {
        private readonly IArticuloRepositorio _repo;
        private readonly IMapper _mapper;

        public ArticulosController(IArticuloRepositorio repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var entidades = await _repo.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<ArticuloDto>>(entidades);
            return Ok(dtos);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var entidad = await _repo.GetByIdAsync(id);
            if (entidad == null) return NotFound();
            return Ok(_mapper.Map<ArticuloDto>(entidad));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ArticuloDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var entidad = _mapper.Map<Articulo>(dto);
            var creado = await _repo.AddAsync(entidad);
            var creadoDto = _mapper.Map<ArticuloDto>(creado);
            return CreatedAtAction(nameof(Get), new { id = creadoDto.Id }, creadoDto);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ArticuloDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (id != dto.Id) return BadRequest("Id mismatch");

            var entidad = _mapper.Map<Articulo>(dto);
            var updated = await _repo.UpdateAsync(entidad);
            if (!updated) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
