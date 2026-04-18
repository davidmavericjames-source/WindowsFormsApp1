using StudentNamespace;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class frmStudentInfo : Form
    {
        public frmStudentInfo()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            StudentInfo student = new StudentInfo(txtStudentID.Text, txtLastName.Text, txtFirstName.Text);

            lstStudentID.Items.Add(student.StudentID);
            lstLastName.Items.Add(student.LastName);
            lstFirstName.Items.Add(student.FirstName);

            txtStudentID.Clear();
            txtLastName.Clear();
            txtFirstName.Clear();
        }
    }
}

namespace StudentNamespace
{
    public class StudentInfo
    {
        private string studentID;
        private string lastName;
        private string firstName;

        public string StudentID
        {
            get { return this.studentID; }
            set { studentID = value; }
        }

        public string LastName
        {
            get { return this.lastName; }
            set { lastName = value; }
        }

        public string FirstName
        {
            get { return this.firstName; }
            set { firstName = value; }
        }

        public StudentInfo()
        {
            this.studentID = "";
            this.lastName = "";
            this.firstName = "";
        }

        public StudentInfo(string studentID)
        {
            this.studentID = studentID;
            this.lastName = "";
            this.firstName = "";
        }

        public StudentInfo(string studentID, string lastName, string firstName)
        {
            this.studentID = studentID;
            this.lastName = lastName;
            this.firstName = firstName;
        }

    }
}
