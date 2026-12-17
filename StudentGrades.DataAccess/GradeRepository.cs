using StudentGrades.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace StudentGrades.DataAccess
{
    public class GradeRepository
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["StudentGradesConn"].ConnectionString;

        public List<Student> GetAllStudents()
        {
            var list = new List<Student>();
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT Id, FirstName, LastName FROM Students", conn);
                conn.Open();
                SqlDataReader r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new Student
                    {
                        Id = (int)r["Id"],
                        FirstName = r["FirstName"].ToString(),
                        LastName = r["LastName"].ToString()
                    });
                }
            }
            return list;
        }

        public List<Course> GetAllCourses()
        {
            var list = new List<Course>();
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT Id, Title, Credits FROM Courses", conn);
                conn.Open();
                SqlDataReader r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new Course
                    {
                        Id = (int)r["Id"],
                        Title = r["Title"].ToString(),
                        Credits = (int)r["Credits"]
                    });
                }
            }
            return list;
        }

        // INNER JOIN ilə tələbə və fənn adı
        public List<GradeDetailDto> GetAllWithDetails()
        {
            var list = new List<GradeDetailDto>();
            string sql = @"SELECT g.Id, g.StudentId, (s.FirstName + ' ' + s.LastName) AS StudentName, 
                                  g.CourseId, c.Title AS CourseName, g.Score
                           FROM Grades g
                           INNER JOIN Students s ON g.StudentId = s.Id
                           INNER JOIN Courses c ON g.CourseId = c.Id";

            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader r = cmd.ExecuteReader();
                while (r.Read())
                {
                    list.Add(new GradeDetailDto
                    {
                        Id = (int)r["Id"],
                        StudentId = (int)r["StudentId"],
                        StudentName = r["StudentName"].ToString(),
                        CourseId = (int)r["CourseId"],
                        CourseName = r["CourseName"].ToString(),
                        Score = (int)r["Score"]
                    });
                }
            }
            return list;
        }

        // AVG(Score * 1.0) ilə tələbənin orta balı
        public double? GetAverageByStudent(int studentId)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT AVG(Score * 1.0) FROM Grades WHERE StudentId = @StudentId", conn);
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                    return null;

                return Convert.ToDouble(result);
            }
        }

        public bool Exists(int studentId, int courseId)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Grades WHERE StudentId = @StudentId AND CourseId = @CourseId", conn);
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                cmd.Parameters.AddWithValue("@CourseId", courseId);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public void Add(Grade grade)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Grades (StudentId, CourseId, Score) VALUES (@StudentId, @CourseId, @Score)", conn);
                cmd.Parameters.AddWithValue("@StudentId", grade.StudentId);
                cmd.Parameters.AddWithValue("@CourseId", grade.CourseId);
                cmd.Parameters.AddWithValue("@Score", grade.Score);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Grade grade)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Grades SET Score = @Score WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", grade.Id);
                cmd.Parameters.AddWithValue("@Score", grade.Score);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Grades WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}