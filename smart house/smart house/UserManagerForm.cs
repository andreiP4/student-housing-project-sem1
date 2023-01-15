using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace smart_house
{
    public partial class UserManagerForm : Form
    {
        private App app;
        private login login;
        public UserManagerForm(App app, login login)
        {
            InitializeComponent();
            this.app = app;
            this.login = login;
        }
        public void ClearFields()
        {
            this.textBoxAdminPassword.Text = String.Empty;
            this.textBoxAdminUsername.Text = String.Empty;
            this.textBoxStudentAddressID.Text = String.Empty;
            this.textBoxStudentFirstName.Text = String.Empty;
            this.textBoxStudentLastName.Text = String.Empty;
            this.textBoxStudentPassword.Text = String.Empty;
            this.textBoxStudentPhone.Text = String.Empty;
            this.textBoxStudentRoomNumber.Text = String.Empty;
            this.textBoxStudentUsername.Text = String.Empty;

        }

        private void buttonAddStudent_Click(object sender, EventArgs e)
        {
            Student s = new Student();
            s.StudentID = s.StudentIDSeeder;
            s.StudentIDSeeder++;
            s.Username = textBoxStudentUsername.Text;
            s.Password = textBoxStudentPassword.Text;
            s.FirstName = textBoxStudentFirstName.Text;
            s.LastName = textBoxStudentLastName.Text;
            s.AddressID = Convert.ToInt32(textBoxStudentAddressID.Text);
            s.RoomNumber = Convert.ToInt32(textBoxStudentRoomNumber.Text);
            s.Phone = textBoxStudentPhone.Text;
            app.AddStudent(s);
            ClearFields();
        }

        private void buttonAddAdmin_Click(object sender, EventArgs e)
        {
            Admin a = new Admin();
            a.AdminID = a.AdminIDSeeder;
            a.AdminIDSeeder++;
            a.Username = textBoxAdminUsername.Text;
            a.Password = textBoxAdminPassword.Text;
            app.AddAdmin(a);
            ClearFields();
        }

        private void buttonBackToLogin_Click(object sender, EventArgs e)
        {
            //login f = new login(app,true);
            this.Hide();
            login.ShowDialog();
            //f.ShowDialog();
            this.Close();
        }
    }
}
