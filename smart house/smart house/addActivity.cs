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
    public partial class addActivity : Form
    {
        App app;
        login login;
        List<Student> participants = new List<Student>();
        List<Student> students;
        public addActivity(App app, login login)
        {
            InitializeComponent();
            this.app = app;
            this.login = login;

            students = app.Students;

            foreach (var person in students)
            {
                comboBoxParticipants.Items.Add(person.FirstName + " " + person.LastName);
            }

            foreach (var activitytype in Enum.GetValues(typeof(ActivityType)))
            {
                comboBoxActivityType.Items.Add(activitytype);
            }

            
        }
        private void comboBoxParticipants_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = comboBoxParticipants.SelectedIndex;
            participants.Add(students[index]);
        }


        private void buttonAdd_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text;
            string description = textBoxDescription.Text;
            string date = textBoxDate.Text;
            string time = textBoxTime.Text;

            Enum.TryParse(comboBoxActivityType.SelectedItem.ToString(), out ActivityType selectedActivityType);

            //Activity a = new Activity();
            //a.ActivityID = a.ActivityIDSeeder;
            //a.ActivityIDSeeder++;
            //a.Name = name;
            //a.Description = description;
            //a.Date = date;
            //a.time = time;
            //a.Type = selectedActivityType;
            //a.Participants = participants;
            //_app.AddActivity(a);
            //Activity activity = new Activity(name, description, date, time, participants, selectedActivityType);
            //app.AddActivity(activity, app.GetStudent(app.LoggedInUser));

            //MessageBox.Show(activity.Name);

        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            schedule form = new schedule(app, login);
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void textBoxName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
