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
        private App1 app;
        private login login;
        private User1 loggedInUser;
        private Student loggedInStudent;
        List<Complaint1> complaintsReceived = new List<Complaint1>();
        public main(App1 app, login login)
        {
            InitializeComponent();
            this.app = app;
            this.login = login;

            var PATH = Path.Combine(Directory.GetCurrentDirectory(), "Student.csv");


            loggedInUser = app.LoggedInUser;
            loggedInStudent = app.GetStudent(loggedInUser);

            foreach (var complaint in app.Complaints)
            {
                foreach (var person in complaint.PeopleInvolved)
                {
                    if (person == loggedInStudent)
                    {
                        complaintsReceived.Add(complaint);
                    }
                }
            }



        }
            
            //MessageBox.Show(app.GetStudent(app.LoggedInUser).ComplaintsReceived.ToString());
       

        private void buttonMainRules_Click(object sender, EventArgs e)
        {
            rules f2 = new rules(app, login);
            this.Hide();
            f2.ShowDialog();
            this.Close();
        }

        private void buttonMainSchedule_Click(object sender, EventArgs e)
        {
            schedule f3 = new schedule(app, login);
            this.Hide();
            f3.ShowDialog();
            this.Close();
        }

        private void buttonMainComplaints_Click(object sender, EventArgs e)
        {
            complaints f4 = new complaints(app, login);
            this.Hide();
            f4.ShowDialog();
            this.Close();
        }
        public void main_FormClosing(object sender, EventArgs e)
        {
            login.Close();
        }
    }
}
