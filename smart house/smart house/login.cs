using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace smart_house
{
    public partial class login : Form
    {
        List<Student> studentList;
        List<User> userList;

        public login()
        {
            InitializeComponent();

            var PATH = Path.Combine(Directory.GetCurrentDirectory(), "Student.csv");

            studentList = new List<Student>();
            userList = new List<User>();

            var lines = File.ReadAllLines(PATH);
            for (var i = 1; i < lines.Length; i += 1)
            {
                var line = lines[i];
                IList<string> data = line.Split(new string[] {","}, StringSplitOptions.RemoveEmptyEntries);

                userList.Add(new User(data[1], data[2]));
                studentList.Add(new Student(userList[i - 1].Username, userList[i - 1].Password, data[3], data[4], data[5], Convert.ToInt16(data[6]), Convert.ToInt16(data[7])));
            }

            foreach(var student in studentList)
            {
                listBox1.Items.Add(student.FirstName + " - " + student.LastName);
            }

            
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string enteredName, enteredPassword, correctName, correctPassword;
            bool isNameCorrect, isPasswordCorrect;
            enteredName = textBoxLoginName.Text;
            enteredPassword = textBoxLoginPassword.Text;


            isNameCorrect = false;
            isPasswordCorrect = false;

            for(int i = 0; i < userList.Count; i++)
            {
                if (string.Compare(enteredName, userList[i].Username) == 0)
                {
                    correctName = userList[i].Username;
                    isNameCorrect = true;
                }
                if (string.Compare(enteredPassword, userList[i].Password) == 0)
                {
                    correctPassword = userList[i].Password;
                    isPasswordCorrect = true;
                }
            }

            if (isNameCorrect == true && isPasswordCorrect == true)
            {
                main f1 = new main();
                this.Hide();
                f1.Show();
            }
            else
            {
                MessageBox.Show("The authentication details are incorrect.");
            }

        }
    }
}
