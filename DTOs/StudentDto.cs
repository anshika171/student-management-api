using System.ComponentModel.DataAnnotations;

namespace StudentApi.DTOs
{
    public class StudentDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Range(18, 60)]
        public int Age { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Course { get; set; } = string.Empty;
    }
}