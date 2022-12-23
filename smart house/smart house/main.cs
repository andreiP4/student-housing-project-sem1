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
        private App app;
        private login login;
        private User loggedInUser;
        private Student loggedInStudent;
        List<Complaint> complaintsReceived = new List<Complaint>();
        public main(App app, login login)
        {
            InitializeComponent();
            this.app = app;
            this.login = login;

            var PATH = Path.Combine(Directory.GetCurrentDirectory(), "Student.csv");


            loggedInUser = app.LoggedInUser;
            loggedInStudent = app.GetStudent(loggedInUser);


            //loggedInStudent.ReceiveComplaint();


            complaintsReceived = loggedInStudent.ComplaintsReceived;

            //if (complaintsReceived.Count > 0)
            //{
            //    foreach (Complaint complaint in complaintsReceived)
            //    {
            //        listBoxReminders.Items.Add(complaint.Type);
            //    }
            //}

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
