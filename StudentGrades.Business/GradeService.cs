using StudentGrades.DataAccess;
using StudentGrades.Entities;
using System;
using System.Collections.Generic;

namespace StudentGrades.Business
{
    public class GradeService
    {
        private readonly GradeRepository _repo = new GradeRepository();

        public List<Student> GetStudents() => _repo.GetAllStudents();
        public List<Course> GetCourses() => _repo.GetAllCourses();
        public List<GradeDetailDto> GetAllWithDetails() => _repo.GetAllWithDetails();
        public double? GetAverageByStudent(int studentId) => _repo.GetAverageByStudent(studentId);

        public void AddGrade(Grade grade)
        {
            if (grade.Score < 0 || grade.Score > 100)
                throw new Exception("Qiymət 0–100 aralığında olmalıdır!");

            if (_repo.Exists(grade.StudentId, grade.CourseId))
                throw new Exception("Bu tələbəyə həmin fəndən artıq qiymət yazılıb! Yeniləmək üçün 'Yenilə' düyməsini sıxın.");

            _repo.Add(grade);
        }

        public void UpdateGrade(Grade grade)
        {
            if (grade.Score < 0 || grade.Score > 100)
                throw new Exception("Qiymət 0–100 aralığında olmalıdır!");

            _repo.Update(grade);
        }

        public void DeleteGrade(int id)
        {
            _repo.Delete(id);
        }
    }
}