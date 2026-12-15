using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    public class Games
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public bool InLibrary { get; set; } = false;

        public bool OnWishlist { get; set; } = true;

        public int Achievements { get; set; }

        public bool IsCompleted { get; set; } = false;

        public int Rating { get; set; }

        public string Image {get;set;} = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}