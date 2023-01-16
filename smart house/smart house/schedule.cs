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
    public partial class schedule : Form
    {
        private App app;
        private login login;

        public schedule(App app, login login)
        {
            InitializeComponent();
            this.app = app;
            this.login = login;
        }

        private void buttonScheduleMaim_Click(object sender, EventArgs e)
        {
            main f1 = new main(app, login);
            this.Hide();
            f1.ShowDialog();
            this.Close();
        }

        private void buttonScheduleRules_Click(object sender, EventArgs e)
        {
            rules f2 = new rules(app, login);
            this.Hide();
            f2.ShowDialog();
            this.Close();
        }
        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void buttonScheduleComplaints_Click(object sender, EventArgs e)
        {
            complaints f4 = new complaints(app, login);
            this.Hide();
            f4.ShowDialog();
            this.Close();
        }
        public void schedule_FormClosing(object sender, EventArgs e)
        {
            login.Close();
        }

        private void buttonScheduleAddActivity_Click(object sender, EventArgs e)
        {
            addActivity addActivityForm = new addActivity(app, login);
            this.Hide();
            addActivityForm.ShowDialog();
            this.Close();
        }

        private void buttonAddTask_Click(object sender, EventArgs e)
        {
            addTaskForm addTaskForm = new addTaskForm(app, login);
            this.Hide();
            addTaskForm.ShowDialog();
            this.Close();
        }

        private void scheduleListBox_Click(object sender, EventArgs e)
        {

            //Activity selectedActivity = ;
            //name.Text = selectedComplaint.Type.ToString();
        }

        
    }
}
