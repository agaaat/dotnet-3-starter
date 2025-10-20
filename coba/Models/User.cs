using System.ComponentModel.DataAnnotations;

namespace coba.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public string Email { get; set; }

        public int Age { get; set; }
    }
}

