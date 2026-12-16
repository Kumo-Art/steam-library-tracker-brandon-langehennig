using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;

namespace steam_library_tracker_brandon_langehennig2.Repos
{
    public interface IGamesRepository
    {
        Task<List<Games>> GetAllAsync();

        Task<Games> AddAsync(Games game);

        Task<Games> GetByIdAsync(int id);

        Task UpdateAsync(Games game);

        Task DeleteAsync(Games game);
    }
}