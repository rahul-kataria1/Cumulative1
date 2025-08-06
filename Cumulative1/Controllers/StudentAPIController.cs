using Microsoft.AspNetCore.Mvc;
using Cumulative1.Models;
using MySql.Data.MySqlClient;
using System.Diagnostics;

namespace Cumulative1.Controllers
{
    [Route(template: "api/Student")]
    [ApiController]
    public class StudentAPIController : ControllerBase
    {
        // Creating a private field that can only be initialized once named _context
        private readonly SchoolDbContext _context;

        public StudentAPIController(SchoolDbContext context)
        {
            _context = context;
        }

        [HttpGet(template: "StudentList")]

        // This method will return a list of students
        public List<Student> ListStudent()
        {
            // Declaring Students variable with a list and a type of student
            List<Student> Students = new List<Student>();

            // Creating a connection to the database
            using (MySqlConnection Connection = _context.AccessDatabase())
            {
                Connection.Open(); // Connects to the Database

                // Call the Create method to initiate the search Query
                MySqlCommand Command = Connection.CreateCommand(); 

                string Query = "Select * from students";

                Command.CommandText = Query; 

                // This will send a query search request to the database
                using (MySqlDataReader DataResult = Command.ExecuteReader())
                {
                    // Loop will go through Query until record returns false
                    while (DataResult.Read())
                    {
                        Student Student = new Student(); 

                        Student.StudentId = Convert.ToInt32(DataResult["studentid"]);
                        Student.StudentFirstName = DataResult["studentfname"].ToString();
                        Student.StudentLastName = DataResult["studentlname"].ToString();
                        Student.StudentNumber = DataResult["studentnumber"].ToString();
                        Student.StudentEnrolDate = Convert.ToDateTime(DataResult["enroldate"]);

                        Students.Add(Student);
                    }
                }
            }
            return Students;
        }

        [HttpGet(template: "FindStudent")]

        // This Method will return a specific student
        public Student FindStudent(int studentId)
        {
            Student Student = new Student();

            using (MySqlConnection Connection = _context.AccessDatabase())
            {
                Connection.Open();

                string Query = "select * from students where studentid = @key"; 

                MySqlCommand Command = Connection.CreateCommand();

                Command.Parameters.AddWithValue("@key", studentId); 
                Command.CommandText = Query;
                Command.Prepare();

                using (MySqlDataReader DataResult = Command.ExecuteReader())
                {
                    while (DataResult.Read())
                    {
                        // This will Store values into Student
                        Student.StudentId = Convert.ToInt32(DataResult["studentid"]);
                        Student.StudentFirstName = DataResult["studentfname"].ToString();
                        Student.StudentLastName = DataResult["studentlname"].ToString();
                        Student.StudentNumber = DataResult["studentnumber"].ToString();
                        Student.StudentEnrolDate = Convert.ToDateTime(DataResult["enroldate"]);

                    }
                }
            }
            return Student;
        }
        [HttpPost(template: "AddStudent")] // Route to Add student 
       
        // Creating a method to add a student and returns student id
        public int AddStudent([FromBody] Student StudentData)
        {
            using (MySqlConnection Connection = _context.AccessDatabase())
            {
                Connection.Open(); 

                // Query string for inserting new student
                string query = "INSERT INTO students(studentfname, studentlname, studentnumber, enroldate) VALUE(@firstname, @lastname, @studentnumber, @enroldate)";

                // This object is created to send too database
                MySqlCommand Command = Connection.CreateCommand();
                
                Command.Parameters.AddWithValue("@firstname", StudentData.StudentFirstName);
                Command.Parameters.AddWithValue("@lastname", StudentData.StudentLastName);
                Command.Parameters.AddWithValue("@studentnumber", StudentData.StudentNumber);
                Command.Parameters.AddWithValue("@enroldate", StudentData.StudentEnrolDate);

                Command.CommandText = query;

                // Executing Query
                Command.ExecuteNonQuery();
                return Convert.ToInt32(Command.LastInsertedId); // This will return inserted student id as a number
            }
            return 0; // return 0 if failed to create
        }
        [HttpDelete(template: "DeleteStudent")]
        // Creating a method to delete a specific student record
        public int DeleteStudent(int studentId)
        {
            using (MySqlConnection Connection = _context.AccessDatabase())
            {
                Connection.Open();

                string query = "Delete From students where studentid = @id"; 

                MySqlCommand Command = Connection.CreateCommand();
                Command.Parameters.AddWithValue("@id", studentId); 

                Command.CommandText = query; 

                return Command.ExecuteNonQuery(); // This will Execute Query Search
            }
            return 0;
        }
    }
}