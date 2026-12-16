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

        public async Task<ActionResult<List<GamesResponseDto>>> GetAllAsync()
        {
            return Ok(await _services.GetAllAsync());
        }




        [HttpGet("getbyid/{id}")]

        public async Task<ActionResult<GamesResponseDto>> GetByIdAsync(int id)
        {
            GamesResponseDto? game = await _services.GetByIdAsync(id);

            if(game is null)
            {
                return NotFound();
            }

            return Ok(game);
        }

        [HttpPost("add")]
         
         public async Task<ActionResult<GamesResponseDto>> AddGameAsync([FromBody] GamesCreateDto dto)
        {
              GamesResponseDto game = await _services.CreatedAsync(dto);

              return CreatedAtAction(
                  nameof(GetByIdAsync),
                  new{id = game.Id},
                  game
              );
        }
      

        [HttpPut("update/{id}")]
        
        public async Task<ActionResult<GamesResponseDto>> UpdateAsync(int id, [FromBody] GamesUpdateDto dto)
        {
            GamesResponseDto? game = await _services.UpdateAsync(id,dto);

            if(game is null)
            {
                return NotFound();
            }

            return Ok(game);
        }



        [HttpDelete("delete/{id}")]

        public async Task<IActionResult> DeleteAsync(int id)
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