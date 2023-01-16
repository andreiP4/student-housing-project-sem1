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
    public partial class complaints : Form
    {
        private App _app;
        private login _login;
        private List<Complaint> complaintList = new List<Complaint>();
        private Student user;
        public complaints(App app, login login)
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
            main f1 = new main(_app, _login);
            this.Hide();
            f1.ShowDialog();
            this.Close();
        }

        private void buttonComplaintsRules_Click(object sender, EventArgs e)
        {
            rules f2 = new rules(_app, _login);
            this.Hide();
            f2.ShowDialog();
            this.Close();
        }

        private void buttonComplaintsSchedule_Click(object sender, EventArgs e)
        {
            schedule f3 = new schedule(_app, _login);
            this.Hide();
            f3.ShowDialog();
            this.Close();
        }

        private void regComp_Click(object sender, EventArgs e)
        {
            regular f5= new regular(_app, _login);
            this.Hide();
            f5.ShowDialog();
            this.Close();
        }

        private void adminComp_Click(object sender, EventArgs e)
        {
            adminComp f6= new adminComp(_app, _login);  
            this.Hide();
            f6.ShowDialog();
            this.Close();
        }
        public void complaints_FormClosing(object sender, EventArgs e)
        {
            _login.Close();
        }

        private void listBoxComplaints_Click(object sender, EventArgs e)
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
