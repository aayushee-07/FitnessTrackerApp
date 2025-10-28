using System;
using System.ComponentModel.DataAnnotations;

namespace _fitnesstrackerApp441.Models
{
    public class Activity
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        public int Age { get; set; }

        [Required]
        public int Duration { get; set; } // in minutes

        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Now;

        // ✅ New field
        public int Calories { get; set; }
    }
}
