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
            string date = dateTimePicker1.Text;

            Enum.TryParse(comboBoxActivityType.SelectedItem.ToString(), out ActivityType selectedActivityType);

            Activity activity = new Activity(name, description, date, participants, selectedActivityType);
            app.AddActivity(activity);
            schedule form = new schedule(app, login);
            this.Hide();
            form.ShowDialog();
            this.Close();

        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            schedule form = new schedule(app, login);
            this.Hide();
            form.ShowDialog();
            this.Close();
        }
    }
}
