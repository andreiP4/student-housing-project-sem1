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
        private App _app;
        private LoginForm _login;
        public UserManagerForm(App app, LoginForm login)
        {
            InitializeComponent();
            _app = app;
            _login = login;
            foreach (Student s in _app.Students)
            {
                comboBoxRemoveStudent.Items.Add(s.Username);
            }

            foreach (Admin a in _app.Admins)
            {
                comboBoxRemoveAdmin.Items.Add(a.Username);
            }
        }
        public void ClearFields()
        {
            textBoxAdminPassword.Text = String.Empty;
            textBoxAdminUsername.Text = String.Empty;
            textBoxStudentAddressID.Text = String.Empty;
            textBoxStudentFirstName.Text = String.Empty;
            textBoxStudentLastName.Text = String.Empty;
            textBoxStudentPassword.Text = String.Empty;
            textBoxStudentPhone.Text = String.Empty;
            textBoxStudentRoomNumber.Text = String.Empty;
            textBoxStudentUsername.Text = String.Empty;
            comboBoxRemoveStudent.SelectedIndex = -1;
            comboBoxRemoveAdmin.SelectedIndex = -1;
            comboBoxRemoveStudent.Items.Clear();
            comboBoxRemoveAdmin.Items.Clear();

            foreach (Student s in _app.Students)
            {
                comboBoxRemoveStudent.Items.Add(s.Username);
            }

            foreach (Admin a in _app.Admins)
            {
                comboBoxRemoveAdmin.Items.Add(a.Username);
            }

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
            _app.AddStudent(s);
            ClearFields();
        }

        private void buttonAddAdmin_Click(object sender, EventArgs e)
        {
            Admin a = new Admin();
            a.AdminID = a.AdminIDSeeder;
            a.AdminIDSeeder++;
            a.Username = textBoxAdminUsername.Text;
            a.Password = textBoxAdminPassword.Text;
            _app.AddAdmin(a);
            ClearFields();
        }

        private void buttonBackToLogin_Click(object sender, EventArgs e)
        {
            this.Hide();
            _login.ShowDialog();
            this.Close();
        }

        private void buttonRemoveStudent_Click(object sender, EventArgs e)
        {
            foreach (Student s in _app.Students)
            {
                if (s.Username == comboBoxRemoveStudent.SelectedItem.ToString())
                {
                    foreach (Complaint c in _app.Complaints)
                    {
                        if (c.Creator.StudentID == s.StudentID)
                            _app.RemoveComplaint(c);

                        foreach (Student st in c.PeopleInvolved)
                        {
                            if (s.StudentID == st.StudentID)
                                c.PeopleInvolved.Remove(st);
                        }
                    }

                    foreach (Task t in _app.Tasks)
                    {
                        if (t.AssignedStudent.StudentID == s.StudentID)
                            _app.RemoveTask(t);
                    }

                    foreach (Activity a in _app.Activities)
                    {
                        foreach (Student st in a.Participants)
                            if (s.StudentID == st.StudentID)
                                a.Participants.Remove(st);
                    }
                    
                    _app.RemoveStudent(s);
                    comboBoxRemoveStudent.Items.Remove(comboBoxRemoveStudent.SelectedItem);
                    ClearFields();
                    break;
                }
            }
        }

        private void buttonRemoveAdmin_Click(object sender, EventArgs e)
        {
            foreach (Admin a in _app.Admins)
            {
                if (a.Username == comboBoxRemoveAdmin.SelectedItem.ToString())
                {
                    _app.RemoveAdmin(a);
                    comboBoxRemoveAdmin.Items.Remove(comboBoxRemoveAdmin.SelectedItem);
                    ClearFields();
                    break;
                }
            }
        }
    }
}
