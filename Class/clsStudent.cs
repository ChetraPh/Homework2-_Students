using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Manage_Student.Classes
{
    [Table("Students")]
    public class clsStudent
    {
        // private field or attribute field
        [Key]
        private int studentId;
        private string studentName;
        private string email;

        private StudentStatus StuStatus;
        public StudentStatus Status
        {
            get { return this.StuStatus; }
            set { this.StuStatus = value; }
        }
        // properties Public

        public int ID
        {
            get { return studentId; }
            set { studentId = value; }
        }
        public string Name
        {
            get { return this.studentName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name Cannot be Empty !");
                this.studentName = value;
            }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }
    }
    // enum status
    public enum StudentStatus
    {
        Inserted,
        Deleted,
        Modified,
        Unchanged
    }
}
