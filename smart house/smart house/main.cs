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


            if (complaintsReceived.Count > 0)
            {
                for (int i = 0; i < complaintsReceived.Count; i++)
                {
                    Panel panel = new Panel();
                    panel.Name = "panel";
                    Label label = new Label();
                    label.Text = complaintsReceived[i].Type.ToString();
                    panel.Size = new Size(90, 150);
                    panel.Controls.Add(label);
                    panel.BackColor = Color.LightGray;
                    panel.Visible = true;
                    flowLayoutPanelRemiders.Controls.Add(panel);
                }
            }

        }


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
