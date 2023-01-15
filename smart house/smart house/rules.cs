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
    public partial class rules : Form
    {
        private App app;
        private login login;
        public rules(App app, login login)
        {
            InitializeComponent();
            this.app = app;
            this.login = login;

            labelHouseRules.Text = app.HouseRules;

            foreach(Student student in app.Students)
            {
                listBoxStudents.Items.Add(student.FirstName + " " + student.LastName);
            }
        }

        private void buttonRulesMain_Click(object sender, EventArgs e)
        {
            main f1 = new main(app, login);
            this.Hide();
            f1.ShowDialog();
            this.Close();
        }

        private void buttonRulesSchedule_Click(object sender, EventArgs e)
        {
            schedule f3 = new schedule(app, login);
            this.Hide();
            f3.ShowDialog();
            this.Close();
        }

        private void buttonRulesComplaints_Click(object sender, EventArgs e)
        {
            complaints f4 = new complaints(app, login);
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

            studentDetailsForm form = new studentDetailsForm(student);
            form.Show();
        }
    }
}
