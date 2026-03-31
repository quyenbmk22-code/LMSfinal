using static System.Collections.Specialized.BitVector32;

namespace LMSfinal.Models.EF
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        // giang vien

        public string InstructorId { get; set; }
        public ApplicationUser Instructor { get; set; }
        public List<Section> Sections { get; set; } = new();
        public List<Enrollment> Enrollments { get; set; } = new();

    }
}