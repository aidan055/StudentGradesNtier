namespace StudentGrades.Entities
{
    public class GradeDetailDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public int Score { get; set; }
    }
}