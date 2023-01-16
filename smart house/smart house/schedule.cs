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
        private List<Activity> activitiesReceived = new List<Activity>();
        private List<Task> tasksReceived = new List<Task>();
        private List<SpecialEvent> specialEventsReceived = new List<SpecialEvent>();

        public schedule(App app, login login)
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
                listBoxSpecEvents.Items.Add(se.Name);
            }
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

        private void listBoxSchedule_Click(object sender, EventArgs e)
        {
            //Task task = tasksReceived[listBoxTasks.SelectedIndex];
            //labelName.Text
            //labelType.Text
            //labelDate.Text
            //labelPeople.Text
            //textBoxDescription.Text
        }

        private void listBoxActivities_Click(object sender, EventArgs e)
        {
            //Activity activity = activitiesReceived[listBoxActivities.SelectedIndex];
            //labelName.Text
            //labelType.Text
            //labelDate.Text
            //labelPeople.Text
            //textBoxDescription.Text
        }

        private void listBoxSpecEvents_Click(object sender, EventArgs e)
        {
        //    SpecialEvent specEvent = specialEventsReceived[listBoxSpecEvents.SelectedIndex];
        //    labelName.Text
        //    labelType.Text
        //    labelDate.Text
        //    labelPeople.Text
        //    textBoxDescription.Text
        }


        private void listBoxTasks_SelectedIndexChanged(object sender, EventArgs e)
        {
            Task task = tasksReceived[listBoxTasks.SelectedIndex];
            labelName.Text = task.Name;
            labelType.Text = task.Type.ToString();
            labelDate.Text = task.Date;
            textBoxDescription.Text = task.Description;
            labelPeople.Text = task.AssignedStudent.FirstName + " " + task.AssignedStudent.LastName;
        }

        private void listBoxSpecEvents_SelectedIndexChanged(object sender, EventArgs e)
        {
            SpecialEvent specEvent = specialEventsReceived[listBoxSpecEvents.SelectedIndex];
            labelName.Text = specEvent.Name;
            labelType.Text = specEvent.Type;
            labelDate.Text = specEvent.Date;
            labelPeople.Text = "(none)";
            textBoxDescription.Text = specEvent.Description;
        }

        private void listBoxActivities_SelectedIndexChanged(object sender, EventArgs e)
        {
            Activity activity = activitiesReceived[listBoxActivities.SelectedIndex];
            labelPeople.Text = string.Empty;
            labelName.Text = activity.Name;
            labelType.Text = activity.Type.ToString();
            labelDate.Text = activity.Date;
            textBoxDescription.Text = activity.Description;

            string[] strArr = new string[activity.Participants.Count];

            for(int i = 0; i < activity.Participants.Count; i++)
            {
                strArr[i] = activity.Participants[i].FirstName + " " + activity.Participants[i].LastName;
            }

            string finalParticipants = string.Join(", ", strArr);
 
            labelPeople.Text = finalParticipants;
            

        }
    }
}
