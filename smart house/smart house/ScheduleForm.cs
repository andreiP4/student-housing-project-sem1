using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace smart_house
{
    public partial class ScheduleForm : Form
    {
        private App app;
        private LoginForm login;
        private List<Activity> activitiesReceived = new List<Activity>();
        private List<Task> tasksReceived = new List<Task>();
        private List<SpecialEvent> specialEventsReceived = new List<SpecialEvent>();

        public ScheduleForm(App app, LoginForm login)
        {
            InitializeComponent();
            this.app = app;
            this.login = login;

            foreach (Activity a in app.Activities)
            {
                foreach (Student s in a.Participants)
                {
                    if (s.StudentID == login.LoggedInStudent.StudentID)
                    {
                        activitiesReceived.Add(a);
                        listBoxActivities.Items.Add(a.Name);
                    }
                }
            }

            foreach (Task t in app.Tasks)
            {
                if (t.AssignedStudent.StudentID == login.LoggedInStudent.StudentID)
                {
                    tasksReceived.Add(t);
                    listBoxTasks.Items.Add(t.Name);
                }

            }

            foreach (SpecialEvent se in app.SpecialEvents)
            {
                specialEventsReceived.Add(se);
                listBoxSpecialEvents.Items.Add(se.Name);
            }
        }
        
        public void schedule_FormClosing(object sender, EventArgs e)
        {
            login.Close();
        }

        private void buttonScheduleAddActivity_Click(object sender, EventArgs e)
        {
            AddActivityForm addActivityForm = new AddActivityForm(app, login);
            this.Hide();
            addActivityForm.ShowDialog();
            this.Close();
        }

        private void buttonAddTask_Click(object sender, EventArgs e)
        {
            AddTaskForm addTaskForm = new AddTaskForm(app, login);
            this.Hide();
            addTaskForm.ShowDialog();
            this.Close();
        }

        private void buttonScheduleMain_Click(object sender, EventArgs e)
        {
            MainForm f1 = new MainForm(app, login);
            this.Hide();
            f1.ShowDialog();
            this.Close();
        }

        private void buttonScheduleRules_Click_1(object sender, EventArgs e)
        {
            RulesForm f2 = new RulesForm(app, login);
            this.Hide();
            f2.ShowDialog();
            this.Close();
        }

        private void buttonScheduleComplaints_Click(object sender, EventArgs e)
        {
            ComplaintsForm f4 = new ComplaintsForm(app, login);
            this.Hide();
            f4.ShowDialog();
            this.Close();
        }

        private void listBoxTasks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxTasks.SelectedIndex != -1)
            {
                Task selectedTask = tasksReceived[listBoxTasks.SelectedIndex];
                

                labelName.Text = selectedTask.Name;
                labelDate.Text = selectedTask.Date;
                labelType.Text = selectedTask.Type.ToString();
                labelPeople.Text = selectedTask.AssignedStudent.FirstName + " " + selectedTask.AssignedStudent.LastName;
                textBoxDescription.Text = selectedTask.Description;
            }
            listBoxActivities.SelectedIndex = -1;
            listBoxSpecialEvents.SelectedIndex = -1;
        }

        private void listBoxActivities_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxActivities.SelectedIndex != -1)
            {
                Activity selectedActivity = activitiesReceived[listBoxActivities.SelectedIndex];

                labelName.Text = selectedActivity.Name;
                labelDate.Text = selectedActivity.Date;
                labelType.Text = selectedActivity.Type.ToString();

                labelPeople.Text = selectedActivity.Participants[0].FirstName + " " + selectedActivity.Participants[0].LastName;
                for (int i = 1; i < selectedActivity.Participants.Count; i++)
                {
                    labelPeople.Text = labelPeople.Text + ", " +selectedActivity.Participants[i].FirstName + " " + selectedActivity.Participants[i].LastName;
                }
                textBoxDescription.Text = selectedActivity.Description;
            }
            listBoxSpecialEvents.SelectedIndex = -1;
            listBoxTasks.SelectedIndex = -1;
        }

        private void listBoxSpecialEvents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxSpecialEvents.SelectedIndex != -1)
            {
                SpecialEvent selectedSpecialEvent = specialEventsReceived[listBoxSpecialEvents.SelectedIndex];
                
                labelName.Text = selectedSpecialEvent.Name;
                labelDate.Text = selectedSpecialEvent.Date;
                labelType.Text = selectedSpecialEvent.Type;
                labelPeople.Text = "(none)";
                textBoxDescription.Text = selectedSpecialEvent.Description;
            }
            listBoxActivities.SelectedIndex = -1;
            listBoxTasks.SelectedIndex = -1;
        }
    }
}
