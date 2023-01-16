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
    public partial class ComplaintsForm : Form
    {
        private App _app;
        private LoginForm _login;
        private List<Complaint> complaintList = new List<Complaint>();
        private Student user;
        public ComplaintsForm(App app, LoginForm login)
        {
            InitializeComponent();

            _app = app;
            _login = login;

            user = _login.LoggedInStudent;


            foreach (Complaint c in _app.Complaints)
            {
                foreach (Student s in c.PeopleInvolved)
                {
                    if (s.StudentID == user.StudentID && c.ToAdmin == false)
                    {
                        complaintList.Add(c);
                    }
                }
            }

            if (complaintList.Count > 0)
            {
                foreach (Complaint c in complaintList)
                {
                    listBoxComplaints.Items.Add(c.Type.ToString() + " on " + c.Date);
                }
            }
        }

        private void buttonComplaintsMain_Click(object sender, EventArgs e)
        {
            MainForm f1 = new MainForm(_app, _login);
            this.Hide();
            f1.ShowDialog();
            this.Close();
        }

        private void buttonComplaintsRules_Click(object sender, EventArgs e)
        {
            RulesForm f2 = new RulesForm(_app, _login);
            this.Hide();
            f2.ShowDialog();
            this.Close();
        }

        private void buttonComplaintsSchedule_Click(object sender, EventArgs e)
        {
            ScheduleForm f3 = new ScheduleForm(_app, _login);
            this.Hide();
            f3.ShowDialog();
            this.Close();
        }

        private void regComp_Click(object sender, EventArgs e)
        {
            AddComplaintForm f5= new AddComplaintForm(_app, _login);
            this.Hide();
            f5.ShowDialog();
            this.Close();
        }

        private void adminComp_Click(object sender, EventArgs e)
        {
            AddAdminComplaintForm f6= new AddAdminComplaintForm(_app, _login);  
            this.Hide();
            f6.ShowDialog();
            this.Close();
        }
        public void complaints_FormClosing(object sender, EventArgs e)
        {
            _login.Close();
        }
        

        private void listBoxComplaints_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxComplaints.SelectedIndex != -1)
            {
                Complaint selectedComplaint = complaintList[listBoxComplaints.SelectedIndex];

                labelName.Text = selectedComplaint.Type.ToString();
                labelDate.Text = selectedComplaint.Date;
                if (selectedComplaint.Anonymity == false)
                {
                    labelCreator.Text = selectedComplaint.Creator.FirstName + " " + selectedComplaint.Creator.LastName;
                }
                else
                {
                    labelCreator.Text = "The creator chose to stay anonymous";
                }
                textBox1.Text = selectedComplaint.Comment;
            }
        }
    }
}
