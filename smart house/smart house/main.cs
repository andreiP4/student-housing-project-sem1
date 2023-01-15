using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace smart_house
{
    public partial class main : Form
    {
        private App _app;
        private login _login;
        private Student user;
        
        public main(App app, login login)
        {
            InitializeComponent();
            _app = app;
            _login = login;

            user = _login.LoggedInStudent;

            var PATH = Path.Combine(Directory.GetCurrentDirectory(), "Student.csv");

            

            foreach (Complaint c in _app.Complaints)
            {
                foreach (Student s in c.PeopleInvolved)
                {
                    if (s == user)
                    {
                        listBoxReminders.Items.Add(c.GetInfo());
                    }
                }
            }



        }
            
            //MessageBox.Show(app.GetStudent(app.LoggedInUser).ComplaintsReceived.ToString());
       

        private void buttonMainRules_Click(object sender, EventArgs e)
        {
            rules f2 = new rules(_app, _login);
            this.Hide();
            f2.ShowDialog();
            this.Close();
        }

        private void buttonMainSchedule_Click(object sender, EventArgs e)
        {
            schedule f3 = new schedule(_app, _login);
            this.Hide();
            f3.ShowDialog();
            this.Close();
        }

        private void buttonMainComplaints_Click(object sender, EventArgs e)
        {
            complaints f4 = new complaints(_app, _login);
            this.Hide();
            f4.ShowDialog();
            this.Close();
        }
        public void main_FormClosing(object sender, EventArgs e)
        {
            _login.Close();
        }
    }
}
