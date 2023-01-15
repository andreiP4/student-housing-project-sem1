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
        private App app;
        private login login;
        List<Complaint> complaintsReceived = new List<Complaint>();
        public complaints(App app, login login)
        {
            InitializeComponent();
            this.app = app;
            this.login = login;

            //User1 loggedInUser = app.LoggedInUser;
            //Student loggedInStudent = app.GetStudent(loggedInUser);

            


            //foreach(var complaint in app.Complaints)
            //{
            //    foreach(var person in complaint.PeopleInvolved)
            //    {
            //        if(person == loggedInStudent)
            //        {
            //            complaintsReceived.Add(complaint);
            //        }
            //    }
            //}


            //if (complaintsReceived.Count > 0)
            //{
            //    foreach (Complaint1 complaint in complaintsReceived)
            //    {
            //        listBoxComplaints.Items.Add(complaint.Type);
            //    }
            //}
        }

        private void buttonComplaintsMain_Click(object sender, EventArgs e)
        {
            main f1 = new main(app, login);
            this.Hide();
            f1.ShowDialog();
            this.Close();
        }

        private void buttonComplaintsRules_Click(object sender, EventArgs e)
        {
            rules f2 = new rules(app, login);
            this.Hide();
            f2.ShowDialog();
            this.Close();
        }

        private void buttonComplaintsSchedule_Click(object sender, EventArgs e)
        {
            schedule f3 = new schedule(app, login);
            this.Hide();
            f3.ShowDialog();
            this.Close();
        }

        private void regComp_Click(object sender, EventArgs e)
        {
            regular f5= new regular(app, login);
            this.Hide();
            f5.ShowDialog();
            this.Close();
        }

        private void adminComp_Click(object sender, EventArgs e)
        {
            adminComp f6= new adminComp(app, login);  
            this.Hide();
            f6.ShowDialog();
            this.Close();
        }
        public void complaints_FormClosing(object sender, EventArgs e)
        {
            login.Close();
        }

        private void listBoxComplaints_Click(object sender, EventArgs e)
        {
        //    Complaint1 selectedComplaint = complaintsReceived[listBoxComplaints.SelectedIndex];

        //    labelName.Text = selectedComplaint.Type.ToString();
        //    labelDate.Text = selectedComplaint.Date;
        //    if(selectedComplaint.Anonymity == false)
        //    {
        //        labelCreator.Text = selectedComplaint.ComplaintCreator.FirstName + " " + selectedComplaint.ComplaintCreator.LastName;
        //    }
        //    else
        //    {
        //        labelCreator.Text = "The creator chose to stay anonymous";
        //    }
        //    textBox1.Text = selectedComplaint.Comment;

        }
    }
}
