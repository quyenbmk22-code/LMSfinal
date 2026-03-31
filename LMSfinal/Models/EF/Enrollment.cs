namespace LMSfinal.Models.EF
{
    public class Enrollment
    {
        public int Id { get; set; }
        public DateTime EnrolledDate { get; set; } = DateTime.Now;
        public bool IsPaid { get; set; } // Trạng thái thanh toán (Momo/VNPay)

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }
    }

    public class UserProgress
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int LessonId { get; set; }
        public DateTime CompletedDate { get; set; } = DateTime.Now;
    }

}