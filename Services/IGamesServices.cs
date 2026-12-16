using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using steam_library_tracker_brandon_langehennig2.Dtos;

namespace steam_library_tracker_brandon_langehennig2.Services
{
    public interface IGamesServices
    {
        Task<List<GamesResponseDto>> GetAllAsync();
        Task<GamesResponseDto?> GetByIdAsync(int id);
        Task<GamesResponseDto> CreatedAsync(GamesCreateDto dto);
        Task<GamesResponseDto?> UpdateAsync(int id, GamesUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}