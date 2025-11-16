using System.ComponentModel.DataAnnotations;

namespace StudentApi.Model
{
    public class Student
    {
        [Key]
        public int Id { get; set; } = 0;
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required,MaxLength(10)]
        public string Mobile { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Address1 { get; set; } = string.Empty;
        public string Address2 { get; set; } = string.Empty;
    }
}
