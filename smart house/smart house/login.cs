using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Linq;

namespace smart_house
{
    public partial class login : Form
    {
        List<Student> studentList;
        List<User> userList;
        User loggedInUser;
        App app = new App();

        public login()
        {
            InitializeComponent();

            var PATHstudents = Path.Combine(Directory.GetCurrentDirectory(), "Student.csv");

            studentList = new List<Student>();
            userList = new List<User>();

            var lineStudents = File.ReadAllLines(PATHstudents);
            for (var i = 1; i < lineStudents.Length; i += 1)
            {
                var line = lineStudents[i];
                IList<string> data = line.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);

                userList.Add(new User(data[1], data[2]));
                studentList.Add(new Student(Convert.ToInt16(data[0]), userList[i - 1].Username, userList[i - 1].Password, data[3], data[4], data[5], data[6], data[7]));
            }


            

            var PATHcomplaints = Path.Combine(Directory.GetCurrentDirectory(), "Complaints.csv");
            var linesComplaints = File.ReadAllLines(PATHcomplaints);

            string[] testListBool = new string[linesComplaints.Length];

            for (var i = 1; i < linesComplaints.Length; i += 1)
            {
                var line = linesComplaints[i];
                IList<string> data = line.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);

                List<int> idsPeopleInvolved = new List<int>();
                foreach(var id in data[5])
                {
                    idsPeopleInvolved.Add(Convert.ToInt16(id));
                }

                Enum.TryParse(data[1], out ComplaintType complaintType);
                List<Student> peopleInvolved = app.GetStudentsById(idsPeopleInvolved);

                testListBool[i-1] = data[6];
                //MessageBox.Show(data[6]);
                //string testString = "TRUE";
                string boolLowercase = data[6].ToLower();
                //string boolLowercase = "true";

                app.AddComplaint(new Complaint(Convert.ToInt16(data[0]), data[2], data[3], peopleInvolved, Convert.ToBoolean(boolLowercase), complaintType));
            }

            //MessageBox.Show(string.Join(", ", testListBool));
            



            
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
                if (string.Compare(enteredName, userList[i].Username) == 0 && string.Compare(enteredPassword, userList[i].Password) == 0)
                {
                    correctName = userList[i].Username;
                    correctPassword = userList[i].Password;
                    loggedInUser = userList[i];

                    isNameCorrect = true;
                    isPasswordCorrect = true;
                }
            }

            if (isNameCorrect == true && isPasswordCorrect == true)
            {
                app.LoggedInUser = loggedInUser;
                for(int i = 0; i < studentList.Count; i++)
                {
                    app.AddStudent(studentList[i]);
                }


                main f1 = new main(app);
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
