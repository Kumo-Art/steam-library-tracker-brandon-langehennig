using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.data;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace steam_library_tracker_brandon_langehennig2.Repos
{
    public class GamesRepository : IGamesRepository
    {
    
       private readonly AppDbContext _db;


       public GamesRepository(AppDbContext db)
        {
            _db = db;
        }


        public async Task<Games> AddAsync(Games game)
        {
           _db.Games.Add(game);
           await _db.SaveChangesAsync();
           return game;
        }

        public async Task DeleteAsync(Games game)
        {
            _db.Games.Remove(game);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Games>> GetAllAsync()
        {
            return await _db.Games.ToListAsync();
        }

        public async Task<Games?> GetByIdAsync(int id)
        {
            return await _db.Games.FindAsync(id);
        }

        public async Task UpdateAsync(Games game)
        {
            _db.Games.Update(game);
            await _db.SaveChangesAsync();
        }
    }
}