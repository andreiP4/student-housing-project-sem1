using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace smart_house
{
    public partial class AddActivityForm : Form
    {
        private App _app;
        private LoginForm _login;
        private List<Student> participants = new List<Student>();
        private List<Student> students = new List<Student>();
        public AddActivityForm(App app, LoginForm login)
        {
            InitializeComponent();
            _app = app;
            _login = login;

            foreach (Student s in _app.Students)
            {
                if (_login.LoggedInStudent.AddressID == s.AddressID)
                    students.Add(s);
            }
            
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
            if (index != -1)
            {
                bool personFound = false;
                foreach (Student s in participants)
                {
                    if (students[comboBoxParticipants.SelectedIndex] == s)
                        personFound = true;
                }
                if (!personFound)
                    participants.Add(students[index]);
            }
        }


        private void buttonAdd_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text;
            string description = textBoxDescription.Text;
            string date = dateTimePicker1.Text;

            Enum.TryParse(comboBoxActivityType.SelectedItem.ToString(), out ActivityType selectedActivityType);

            Activity a = new Activity();
            a.Name = name;
            a.Description = description;
            a.Date = date;
            a.Type = selectedActivityType;
            a.Participants = participants;
            _app.AddActivity(a);

            MainForm f1 = new MainForm(_app, _login);
            this.Hide();
            f1.ShowDialog();
            this.Close();

        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            ScheduleForm form = new ScheduleForm(_app, _login);
            this.Hide();
            form.ShowDialog();
            this.Close();
        }
    }
}
