using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace steam_library_tracker_brandon_langehennig2.Dtos
{
    public class GamesResponseDto
    {
         public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public bool InLibrary { get; set; } = false;

        public bool OnWishlist { get; set; } = true;

        public int Achievements { get; set; }

        public bool IsCompleted { get; set; } = false;

        public int Rating { get; set; }

       
    }
}