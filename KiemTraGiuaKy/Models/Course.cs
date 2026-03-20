using System.ComponentModel.DataAnnotations;

namespace KiemTraGiuaKy.Models
{
    public class Course
    {
        public int Id { get; set; }
        [Required] public string Name { get; set; } = string.Empty;
        public string? Image { get; set; }
        public int Credits { get; set; }
        [Required] public string Lecturer { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
