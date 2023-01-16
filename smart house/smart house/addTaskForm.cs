using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace smart_house
{
    public partial class addTaskForm : Form
    {
        App app;
        login login;
        public addTaskForm(App app, login login)
        {
            InitializeComponent();
            this.app = app;
            this.login = login;

            foreach (var taskType in Enum.GetValues(typeof(TaskType)))
            {
                comboBoxTaskType.Items.Add(taskType);
            }
            foreach (var student in app.Students)
            {
                comboBoxAssignedStudent.Items.Add(student.FirstName + " " + student.LastName);
            }

        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text;
            string description = textBoxDescription.Text;
            string date = textBoxDate.Text;
            string time = textBoxTime.Text;

            Enum.TryParse(comboBoxTaskType.SelectedItem.ToString(), out TaskType selectedTaskType);
            Student assignedStudent = app.Students[comboBoxAssignedStudent.SelectedIndex];
            Task t = new Task();
            //t.TaskID = t.taskIDSeeder;
            //t.taskIDSeeder++;
            //t.Name = name;
            //t.Description = description;
            //t.Date = date;
            //t.Type= selectedTaskType;
            //t.AssignedStudent= assignedStudent;
            //_app.AddTask(t);

            
            //Student creator = app.GetStudent(app.LoggedInUser);
            
            //app.AddTask(name, description, date, time, assignedStudent, selectedTaskType, creator);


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
