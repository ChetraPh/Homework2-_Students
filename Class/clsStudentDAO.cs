using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Manage_Student.Classes
{
    public class clsStudentDAO
    {
        // connection to Database
        private string connectionString = "Data Source=DESKTOP-8TGKE6A\\SQLEXPRESS10;Initial Catalog=StudentDB2;User ID=sa;Password=chetra_ph";

        // Colection Student 
        private List<clsStudent> studentList = new List<clsStudent>();

        // Load all Student from Database

        public List<clsStudent> LoadAllStudent()
        {
            using (SqlConnection Con = new SqlConnection(connectionString))
            {
                Con.Open();
                SqlDataAdapter DA = new SqlDataAdapter("select * from Student", Con);
                DataTable dt = new DataTable();
                DA.Fill(dt);

                // Convvert Datatable to List<clsStudent>

                studentList = dt.AsEnumerable().Select(row => new clsStudent
                {
                    ID = int.Parse(row[0].ToString()),
                    Name = row[1].ToString(),
                    Email = row[2].ToString(),
                    Status = StudentStatus.Unchanged
                }).ToList();
            }
            return this.studentList;
        }

        // GetAllStudent

        public List<clsStudent> GetStudentALL()
        {
            string str = "";
            foreach (clsStudent stu in studentList)
                str = str + stu.ID + "\t" + stu.Name + "\t" + stu.Email + "\t\t" + stu.Status + "\n";

            MessageBox.Show(str);

            return this.studentList.FindAll(s =>
                s.Status == StudentStatus.Inserted ||
                s.Status == StudentStatus.Modified ||
                s.Status == StudentStatus.Unchanged);
        }

        // Add new student to memory (not into database yet)
        public void AddStudentToMemory(clsStudent newStudent)
        {
            newStudent.Status = StudentStatus.Inserted;
            studentList.Add(newStudent);
        }

        // Update student in memory (not into database yet)
        public void UpdateStudentInMemory(clsStudent updateStudent)
        {
            var existingStudent = studentList.Find(s => s.ID == updateStudent.ID);

            if (existingStudent != null)
            {
                existingStudent.Name = updateStudent.Name;
                existingStudent.Email = updateStudent.Email;

                if (existingStudent.Status == StudentStatus.Unchanged ||
                    existingStudent.Status == StudentStatus.Modified)
                {
                    existingStudent.Status = StudentStatus.Modified;
                }
                else if (existingStudent.Status == StudentStatus.Inserted)
                {
                    // Keep Inserted Status for new students that need to modify more before
                    // sending all students to database
                    existingStudent.Status = StudentStatus.Inserted;
                }
            }
        }

        // Delete student in memory (not into database yet)
        public void DeleteStudentInMemory(clsStudent deleteStudent)
        {
            var existingStudent = studentList.Find(s => s.ID == deleteStudent.ID);
            if (existingStudent != null)
                existingStudent.Status = StudentStatus.Deleted;
        }


        // Save all (all students) changes to database
        public bool SaveAllStudentToDB()
        {
            var studentsToModification = this.studentList.FindAll(s =>
                s.Status == StudentStatus.Modified ||
                s.Status == StudentStatus.Inserted ||
                s.Status == StudentStatus.Deleted);

            if (studentsToModification.Count == 0)
                return false;

            using (var Con = new SqlConnection(this.connectionString))
            {
                if (Con.State == ConnectionState.Closed)
                    Con.Open();

                int RowAffected = 0;

                foreach (var student in studentsToModification)
                {
                    string Query = "";

                    if (student.Status == StudentStatus.Modified)
                    {
                        Query = "Update Student SET studentName='" + student.Name +
                                "', email='" + student.Email +
                                "' WHERE studentId=" + student.ID;
                    }
                    else if (student.Status == StudentStatus.Deleted)
                    {
                        Query = "Delete From Student WHERE studentId=" + student.ID;
                    }
                    else
                    {
                        Query = "Insert Into Student Values(" +
                                student.ID + ",'" +
                                student.Name + "','" +
                                student.Email + "')";
                    }

                    using (var Cmd = new SqlCommand(Query, Con))
                    {
                        RowAffected = Cmd.ExecuteNonQuery();
                        if (RowAffected > 0) RowAffected++;
                    }
                }

                MessageBox.Show("Rows was affected " + RowAffected + (RowAffected > 1 ? " rows." : " row."));
            }
            return true;
        }
    }
}
