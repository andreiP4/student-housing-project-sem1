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
        private App1 app;
        private login login;
        public UserManagerForm(App1 app, login login)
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
            app.AddStudent(this.textBoxStudentUsername.Text, this.textBoxStudentPassword.Text, this.textBoxStudentFirstName.Text, this.textBoxStudentLastName.Text, this.textBoxStudentPhone.Text, this.textBoxStudentAddressID.Text, this.textBoxStudentRoomNumber.Text);
            app.AddUser(new User1(this.textBoxStudentUsername.Text, this.textBoxStudentPassword.Text));
            ClearFields();
        }

        private void buttonAddAdmin_Click(object sender, EventArgs e)
        {
            app.AddAdmin(this.textBoxAdminUsername.Text, this.textBoxAdminPassword.Text);
            app.AddUser(new User1(this.textBoxAdminUsername.Text, this.textBoxAdminPassword.Text));
            ClearFields();
        }

        private void buttonBackToLogin_Click(object sender, EventArgs e)
        {
            login f = new login(app,true);
            this.Hide();
            f.ShowDialog();
            this.Close();
        }
    }
}
