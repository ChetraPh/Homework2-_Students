using Manage_Student.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentSystem2
{
    public partial class Main : Form
    {
        private readonly clsStudentDAO studentDAO = new clsStudentDAO();
        private clsStudent currentStudent = new clsStudent();

        public Main()
        {
            InitializeComponent();
        }

        private void Main_Load(object sender, EventArgs e)
        {
            studentDAO.LoadAllStudent();
            RefreshData();
        }

        private void RefreshData()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = studentDAO.GetStudentALL();
        }

        private void ClearFields()
        {
            txtID.Clear();
            txtName.Clear();
            txtEmail.Clear();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                clsStudent s = new clsStudent
                {
                    ID = int.Parse(txtID.Text),
                    Name = txtName.Text,
                    Email = txtEmail.Text
                };

                studentDAO.AddStudentToMemory(s);
                RefreshData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            clsStudent s = new clsStudent
            {
                ID = int.Parse(txtID.Text),
                Name = txtName.Text,
                Email = txtEmail.Text
            };

            studentDAO.UpdateStudentInMemory(s);
            RefreshData();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            clsStudent s = new clsStudent
            {
                ID = int.Parse(txtID.Text),
                Name = txtName.Text,
                Email = txtEmail.Text
            };

            studentDAO.DeleteStudentInMemory(s);
            RefreshData();
            ClearFields();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            studentDAO.SaveAllStudentToDB();
            RefreshData();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                currentStudent = (clsStudent)dataGridView1.SelectedRows[0].DataBoundItem;
                txtID.Text = currentStudent.ID.ToString();
                txtName.Text = currentStudent.Name;
                txtEmail.Text = currentStudent.Email;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
