using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace smart_house
{
    public partial class MainForm: Form
    {
        private App _app;
        private LoginForm _login;
        private Student user;
        private List<Complaint> complaintsReceived = new List<Complaint>();
        private List<Activity> activitiesReceived = new List<Activity>();
        private List<Task> tasksReceived = new List<Task>();
        private List<SpecialEvent> specialEventsReceived = new List<SpecialEvent>();
        private List<Panel> panels = new List<Panel>();

        public MainForm(App app, LoginForm login)
        {
            InitializeComponent();
            _app = app;
            _login = login;

            user = _login.LoggedInStudent;

            foreach (Complaint c in _app.Complaints)
            {
                foreach (Student s in c.PeopleInvolved)
                {
                    if (user.StudentID == s.StudentID && c.ToAdmin == false)
                    {
                        complaintsReceived.Add(c);
                    }
                }
            }


            

            foreach (Activity a in _app.Activities)
            {
                foreach (Student s in a.Participants)
                {
                    if (s.StudentID == user.StudentID && DateTime.Parse(a.Date) > DateTime.Now)
                        activitiesReceived.Add(a);
                }
            }

            foreach (Task t in _app.Tasks)
            {
                if (t.AssignedStudent.StudentID == user.StudentID && DateTime.Parse(t.Date) > DateTime.Now)
                    tasksReceived.Add(t);
            }

            foreach (SpecialEvent se in _app.SpecialEvents)
            {
                if (DateTime.Parse(se.Date) > DateTime.Now)
                    specialEventsReceived.Add(se);
            }



            foreach (Complaint c in complaintsReceived)
            {
                Panel panel = new Panel();
                panel.Name = c.Date;
                Label label = new Label();
                label.AutoSize = true;
                label.MaximumSize = new Size(95, 280);
                label.Text = c.GetInfo();
                panel.Size = new Size(95, 185);
                panel.MaximumSize = new Size(95, 280);
                panel.VerticalScroll.Enabled = true;
                panel.Controls.Add(label);
                panel.BackColor = Color.LightGray;
                panel.Visible = true;
                panels.Add(panel);
            }

            foreach (Activity a in activitiesReceived)
            {
                Panel panel = new Panel();
                panel.Name = a.Date;
                Label label = new Label();
                label.AutoSize = true;
                label.MaximumSize = new Size(95, 280);
                label.Text = a.GetInfo();
                panel.Size = new Size(95, 185);
                panel.MaximumSize = new Size(95, 280);
                panel.VerticalScroll.Enabled = true;
                panel.Controls.Add(label);
                panel.BackColor = Color.LightGray;
                panel.Visible = true;
                panels.Add(panel);
            }

            foreach (Task t in tasksReceived)
            {
                Panel panel = new Panel();
                panel.Name = t.Date;
                Label label = new Label();
                label.AutoSize = true;
                label.MaximumSize = new Size(95, 280);
                label.Text = t.GetInfo();
                panel.Size = new Size(95, 185);
                panel.MaximumSize = new Size(95, 280);
                panel.VerticalScroll.Enabled = true;
                panel.Controls.Add(label);
                panel.BackColor = Color.LightGray;
                panel.Visible = true;
                panels.Add(panel);
            }

            foreach (SpecialEvent se in specialEventsReceived)
            {
                Panel panel = new Panel();
                panel.Name = se.Date;
                Label label = new Label();
                label.AutoSize = true;
                label.MaximumSize = new Size(95, 280);
                label.Text = se.GetInfo();
                panel.Size = new Size(95, 185);
                panel.MaximumSize = new Size(95, 280);
                panel.VerticalScroll.Enabled = true;
                panel.Controls.Add(label);
                panel.BackColor = Color.LightGray;
                panel.Visible = true;
                panels.Add(panel);
            }

            if (panels.Count > 1)
                for (int i = 0; i < panels.Count - 1; i++)
                    for (int j = i + 1; j < panels.Count; j++)
                    {
                        DateTime date1;
                        DateTime date2;
                        date1 = DateTime.Parse(panels[i].Name);
                        date2 = DateTime.Parse(panels[j].Name);
                        if (date1 > date2)
                        {
                            Panel p = new Panel();
                            p = panels[i];
                            panels[i] = panels[j];
                            panels[j] = p;
                        }
                    }

            foreach (Panel p in panels)
            {
                flowLayoutPanelRemiders.Controls.Add(p);
            }
        }


        private void buttonMainRules_Click(object sender, EventArgs e)
        {
            RulesForm f2 = new RulesForm(_app, _login);
            this.Hide();
            f2.ShowDialog();
            this.Close();
        }

        private void buttonMainSchedule_Click(object sender, EventArgs e)
        {
            ScheduleForm f3 = new ScheduleForm(_app, _login);
            this.Hide();
            f3.ShowDialog();
            this.Close();
        }

        private void buttonMainComplaints_Click(object sender, EventArgs e)
        {
            ComplaintsForm f4 = new ComplaintsForm(_app, _login);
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
