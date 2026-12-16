using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using steam_library_tracker_brandon_langehennig2.Dtos;
using steam_library_tracker_brandon_langehennig2.Services;

namespace steam_library_tracker_brandon_langehennig2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GamesController : ControllerBase
    {
        private readonly IGamesServices _services;

        public GamesController(IGamesServices services)
        {
            _services = services;
        }

        [HttpGet]

        public async Task<ActionResult<List<GamesResponseDto>>> GetAll()
        {
            return Ok(await _services.GetAllAsync());
        }




        [HttpGet("getbyid/{id}")]

        public async Task<ActionResult<GamesResponseDto>> GetById(int id)
        {
            GamesResponseDto? game = await _services.GetByIdAsync(id);

            if(game is null)
            {
                return NotFound();
            }

            return Ok(game);
        }

        [HttpPost("add")]
         
         public async Task<ActionResult<GamesResponseDto>> AddGame([FromBody] GamesCreateDto dto)
        {
              GamesResponseDto game = await _services.CreatedAsync(dto);

              return CreatedAtAction(
                  nameof(GetById),
                  new{id = game.Id},
                  game
              );
        }
      

        [HttpPut("update/{id}")]
        
        public async Task<ActionResult<GamesResponseDto>> Update(int id, [FromBody] GamesUpdateDto dto)
        {
            GamesResponseDto? game = await _services.UpdateAsync(id,dto);

            if(game is null)
            {
                return NotFound();
            }

            return Ok(game);
        }



        [HttpDelete("delete/{id}")]

        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _services.DeleteAsync(id);

            if (!isDeleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}