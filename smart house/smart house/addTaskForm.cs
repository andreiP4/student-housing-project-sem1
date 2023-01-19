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
    public partial class AddTaskForm : Form
    {
        App _app;
        LoginForm _login;
        public AddTaskForm(App app, LoginForm login)
        {
            InitializeComponent();
            _app = app;
            _login = login;

            foreach (var taskType in Enum.GetValues(typeof(TaskType)))
            {
                comboBoxTaskType.Items.Add(taskType);
            }
            foreach (var student in _app.Students)
            {
                if (_login.LoggedInStudent.AddressID == student.AddressID)
                    comboBoxAssignedStudent.Items.Add(student.FirstName + " " + student.LastName);
            }

        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text;
            string description = textBoxDescription.Text;
            string date = dateTimePicker1.Text;

            Enum.TryParse(comboBoxTaskType.SelectedItem.ToString(), out TaskType selectedTaskType);
            Student assignedStudent = _app.Students[comboBoxAssignedStudent.SelectedIndex];

            Task t = new Task();
            t.Name = name;
            t.Description = description;
            t.Date = date;
            t.Type = selectedTaskType;
            t.AssignedStudent = assignedStudent;
            _app.AddTask(t);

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
