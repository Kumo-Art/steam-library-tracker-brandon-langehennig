using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using steam_library_tracker_brandon_langehennig2.Dtos;
using steam_library_tracker_brandon_langehennig2.Repos;

namespace steam_library_tracker_brandon_langehennig2.Services
{
    public class GamesServices : IGamesServices
    {

        private readonly IGamesRepository _repo;

        public GamesServices(IGamesRepository repo)
        {
            _repo = repo;
        }


        public async Task<GamesResponseDto> CreatedAsync(GamesCreateDto dto)
        {
            Games game = new Games();
            game.Name = dto.Name;
            game.InLibrary = dto.InLibrary;
            game.OnWishlist = dto.OnWishlist;
            game.Achievements = dto.Achievements;
            game.IsCompleted = dto.IsCompleted;
            game.Rating = dto.Rating;
            

            Games saved = await _repo.AddAsync(game);
            return ToDto(saved);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Games? game = await _repo.GetByIdAsync(id);
            if(game is null)
            {
                return false;
            }

            await _repo.DeleteAsync(game);
            return true;
        }

        public async Task<List<GamesResponseDto>> GetAllAsync()
        {
            List<Games> games = await _repo.GetAllAsync();
            return games.Select(ToDto).ToList();
        }

        public async Task<GamesResponseDto?> GetByIdAsync(int id)
        {
            Games? game = await _repo.GetByIdAsync(id);

            if(game is null)
            {
                return null;
            }

            return ToDto(game);
        }

        public async Task<GamesResponseDto?> UpdateAsync(int id, GamesUpdateDto dto)
        {
              Games? game = await _repo.GetByIdAsync(id);
              if(game is null)
            {
                return null;
            }
            
            game.Name = dto.Name;
            game.InLibrary = dto.InLibrary;
            game.OnWishlist = dto.OnWishlist;
            game.Achievements = dto.Achievements;
            game.IsCompleted = dto.IsCompleted;
            game.Rating = dto.Rating;
           

            game.UpdatedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(game);
            return ToDto(game);
        }


        private static GamesResponseDto ToDto(Games game)
        {
            return new GamesResponseDto
            {
                Id = game.Id,
                Name = game.Name,
                InLibrary = game.InLibrary,
                OnWishlist = game.OnWishlist,
                Achievements = game.Achievements,
                IsCompleted = game.IsCompleted,
                Rating = game.Rating
                


            };
        }
    }
}