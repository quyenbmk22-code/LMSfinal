namespace LMSfinal.Models.EF
{
    public class Section
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Order { get; set; } // Thứ tự hiển thị

        public int CourseId { get; set; }
        public Course Course { get; set; }

        public List<Lesson> Lessons { get; set; } = new();
    }

    public class Lesson
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? VideoUrl { get; set; } // Link Youtube/Drive
        public string? Content { get; set; }  // Nội dung văn bản
        public int Order { get; set; }

        public int SectionId { get; set; }
        public Section Section { get; set; }
    }

}
