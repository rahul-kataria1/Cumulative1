using Microsoft.AspNetCore.Mvc;
using Cumulative1.Models;
using MySql.Data.MySqlClient;
using System.Security.Cryptography.X509Certificates;

namespace Cumulative1.Controllers
{
    [Route(template: "api/Course")]
    [ApiController]
    public class CourseAPIController : ControllerBase
    {
        // creating a private field which will only be initialized once named _context
        private readonly SchoolDbContext _context;

        public CourseAPIController(SchoolDbContext context)
        {
            _context = context;
        }

        [HttpGet(template: "FindCourse")]

        public Course FindCourse(string coursecode)
        {
            // Declaring Course variable with a list and a type of course
            Course Course = new Course();

            // This will Create a connection to the database.
            using (MySqlConnection Connection = _context.AccessDatabase())
            {
                Connection.Open(); // This will Connect to the Database

                string Query = $"Select * from courses where coursecode = @key"; // The String Query 

                // This will Call the Create method for search query
                MySqlCommand Command = Connection.CreateCommand(); 
                Command.Parameters.AddWithValue("@key", coursecode);
                Command.CommandText = Query; 
                Command.Prepare();
                using (MySqlDataReader ReaderResult = Command.ExecuteReader())
                {
                    //This loop will go through the rows and stops when Read() return false
                    while (ReaderResult.Read())
                    {
                        // Insert the values into the course object
                        Course.CourseId = Convert.ToInt32(ReaderResult["courseid"]);
                        Course.CourseCode = ReaderResult["coursecode"].ToString();
                        Course.CourseTeacherId = Convert.ToInt32(ReaderResult["teacherid"]);
                        Course.CourseStartDate = Convert.ToDateTime(ReaderResult["finishdate"]);
                        Course.CourseFinishDate = Convert.ToDateTime(ReaderResult["finishdate"]);
                        Course.CourseName = ReaderResult["coursename"].ToString();
                    }
                }
            }
            return Course;
        }

        [HttpGet(template: "listCourses")]
        public List<Course> ListCourses() // This Method will return a list of courses
        {
            List<Course> Courses = new List<Course>(); // This will create an instance of List of courses

            // Connects with Database and closes the connection after retrieving a record
            using (MySqlConnection Connection = _context.AccessDatabase())
            {
                Connection.Open();

                MySqlCommand Command = Connection.CreateCommand();

                // A string query
                string query = "select * from courses"; 

                using (MySqlDataReader ReaderResult = Command.ExecuteReader())
                {
                    while (ReaderResult.Read())
                    {
                        Course Course = new Course();

                        // Insert the values into the course object
                        Course.CourseId = Convert.ToInt32(ReaderResult["courseid"]);
                        Course.CourseCode = ReaderResult["coursecode"].ToString();
                        Course.CourseTeacherId = Convert.ToInt32(ReaderResult["teacherid"]);
                        Course.CourseStartDate = Convert.ToDateTime(ReaderResult["finishdate"]);
                        Course.CourseFinishDate = Convert.ToDateTime(ReaderResult["finishdate"]);
                        Course.CourseName = ReaderResult["coursename"].ToString();

                        Courses.Add(Course);
                    }
                }
            }
            return Courses;
        }
        [HttpGet(template: "ListCoursesForTeacher")]
        public List<Course> ListCoursesForTeacher(int teacherid)
        {
            List<Course> Courses = new List<Course>();

            using (MySqlConnection Connection = _context.AccessDatabase())
            {
                Connection.Open(); 

                // Declared Query variable to retrieve a record in courses table with the scpecific teacher id
                string Query = $"Select * from courses where teacherid = @key";

                MySqlCommand Command = Connection.CreateCommand();

                Command.Parameters.AddWithValue("@key", teacherid);
                Command.Prepare();

                Command.CommandText = Query; 

                // This will send a query search request to the database
                using (MySqlDataReader ReaderResult = Command.ExecuteReader())
                {

                    // Loop will go through Query until record returns false
                    while (ReaderResult.Read())
                    {
                        Course Course = new Course();

                        // This will stores values into Course
                        Course.CourseId = Convert.ToInt32(ReaderResult["courseid"]);
                        Course.CourseCode = ReaderResult["coursecode"].ToString();
                        Course.CourseTeacherId = Convert.ToInt32(ReaderResult["teacherid"]);
                        Course.CourseStartDate = Convert.ToDateTime(ReaderResult["startdate"]);
                        Course.CourseFinishDate = Convert.ToDateTime(ReaderResult["finishdate"]);
                        Course.CourseName = ReaderResult["coursename"].ToString();

                        Courses.Add(Course);
                    }

                }
                return Courses;
            }
        }
        [HttpPost]
        public int AddCourse([FromBody] Course CourseData)
        {
            using (MySqlConnection Connection = _context.AccessDatabase())
            {
                Connection.Open();

                // String query
                string query = "INSERT INTO courses(coursecode, teacherid, startdate, finishdate, coursename) VALUE(@coursecode, @teacherid, @startdate, @finishdate, @coursename)";

                MySqlCommand Command = Connection.CreateCommand();

                Command.Parameters.AddWithValue("@coursecode", CourseData.CourseCode);
                Command.Parameters.AddWithValue("@teacherid", CourseData.CourseTeacherId);
                Command.Parameters.AddWithValue("@startdate", CourseData.CourseStartDate);
                Command.Parameters.AddWithValue("@finishdate", CourseData.CourseFinishDate);
                Command.Parameters.AddWithValue("@coursename", CourseData.CourseName);

                Command.CommandText = query;

                Command.ExecuteNonQuery();
                return Convert.ToInt32(Command.LastInsertedId); // return the last inserted course id
            }
            return 0;
        }
        [HttpDelete(template: "DeleteCourse")]

        // Declaring a method which will delete a specific course record with course id
        public int DeleteCourse(int courseid)
        {
            using (MySqlConnection connection = _context.AccessDatabase())
            {
                connection.Open();

                string query = "Delete From Courses Where courseid = @id"; 

                MySqlCommand Command = connection.CreateCommand();
                
                Command.Parameters.AddWithValue("@id", courseid);

                Command.CommandText = query;

                return Command.ExecuteNonQuery(); // This will return the rows which has been deleted
            }
            return 0;
        }
    
    }
}