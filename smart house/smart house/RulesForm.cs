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
    public partial class RulesForm : Form
    {
        private App app;
        private LoginForm login;
        public RulesForm(App app, LoginForm login)
        {
            InitializeComponent();
            this.app = app;
            this.login = login;

            label3.Text = app.HouseRules;

            foreach(Student student in app.Students)
            {
                if (login.LoggedInStudent.AddressID == student.AddressID)
                    listBoxStudents.Items.Add(student.FirstName + " " + student.LastName);
            }
        }

        private void buttonRulesMain_Click(object sender, EventArgs e)
        {
            MainForm f1 = new MainForm(app, login);
            this.Hide();
            f1.ShowDialog();
            this.Close();
        }

        private void buttonRulesSchedule_Click(object sender, EventArgs e)
        {
            ScheduleForm f3 = new ScheduleForm(app, login);
            this.Hide();
            f3.ShowDialog();
            this.Close();
        }

        private void buttonRulesComplaints_Click(object sender, EventArgs e)
        {
            ComplaintsForm f4 = new ComplaintsForm(app, login);
            this.Hide();
            f4.ShowDialog();
            this.Close();
        }
        public void rules_FormClosing(object sender, EventArgs e)
        {
            this.login.Close();
        }

        private void listBoxStudents_DoubleClick(object sender, EventArgs e)
        {
            Student student = app.Students[listBoxStudents.SelectedIndex];

            StudentDetailsForm form = new StudentDetailsForm(student);
            form.Show();
        }
    }
}
