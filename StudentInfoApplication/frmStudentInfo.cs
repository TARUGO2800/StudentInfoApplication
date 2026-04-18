using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Studentnamespace;

namespace StudentInfoApplication
{
    public partial class frmStudentInfo : Form
    {
        public frmStudentInfo()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StudentInfo student = new StudentInfo(
            txtID.Text, 
            txtFirstName.Text, 
            txtLastName.Text
            );
            lbID.Items.Add(student.studentID);
            lbLastName.Items.Add(student.lastName);
            lbFirstName.Items.Add(student.firstName);

            txtID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
        }
    }
}

namespace Studentnamespace
{
    public class StudentInfo
    {
        private string ID;
        private string LastName;
        private string FirstName;

        public StudentInfo()
        {

            this.ID = "0";
            this.LastName = "No Name";
            this.FirstName = "No Name";
        }

        public StudentInfo(string iD, string lastName, string firstName)
        {
            ID = iD;
            this.lastName = lastName;
            this.firstName = firstName;
        }

        public string studentID
        {
            get { return this.ID; }
            set { this.ID = value; }
        }
        public string lastName
        {
            get { return this.LastName; }
            set { this.LastName = value; }
        }
        public string firstName
            { 
            get { return this.FirstName; }
            set { this.FirstName = value; } 
        }
    }
}
    