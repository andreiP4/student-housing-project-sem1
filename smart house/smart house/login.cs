using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace smart_house
{
    public partial class login : Form
    {
        List<User> userList;
        User loggedInUser;
        App app = new App();

        public login()
        {
            InitializeComponent();

            //try
            //{
            //    string filename = @"..\..\Data\data.xml";
            //    FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
            //    XmlDictionaryReader reader = XmlDictionaryReader.CreateTextReader(fs, new XmlDictionaryReaderQuotas());
            //    List<Type> auxiliaryTypes = new List<Type>
            //        {
            //            typeof(User),
            //            typeof(Student),
            //            typeof(Admin),
            //            typeof(Complaint),
            //            typeof(Event),
            //            typeof(Activity),
            //            typeof(Task),
            //            typeof(SpecialEvent),
            //            typeof(ComplaintType),
            //            typeof(ActivityType),
            //            typeof(TaskType)
            //        };
            //    DataContractSerializer dcs = new DataContractSerializer(typeof(App), auxiliaryTypes);
            //    app = (App)dcs.ReadObject(reader);
            //    fs.Close();
            //}
            //catch (Exception ex)
            //{ MessageBox.Show(ex.ToString()); }



            var PATHstudents = Path.Combine(Directory.GetCurrentDirectory(), "Student.csv");

            userList = new List<User>();

            var lineStudents = File.ReadAllLines(PATHstudents);
            for (var i = 1; i < lineStudents.Length; i += 1)
            {
                var line = lineStudents[i];
                IList<string> data = line.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);

                userList.Add(new User(data[1], data[2]));

                app.AddStudent(new Student(userList[i - 1].Username, userList[i - 1].Password, data[3], data[4], data[5], data[6], data[7]));
            }


            var PATHcomplaints = Path.Combine(Directory.GetCurrentDirectory(), "Complaints.csv");
            var linesComplaints = File.ReadAllLines(PATHcomplaints);

            string[] testListBool = new string[linesComplaints.Length];

            for (var i = 1; i < linesComplaints.Length; i += 1)
            {
                var line = linesComplaints[i];
                IList<string> data = line.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);

                List<string> peopleInvolvedIds = data[5].Split(',').ToList();

                List<int> idsPeopleInvolved = new List<int>();
                List<Student> peopleInvolved = new List<Student>();
                foreach (var id in peopleInvolvedIds)
                {
                    Student studentById = app.GetStudentById(Convert.ToInt32(id));
                    peopleInvolved.Add(studentById);
                }

                testListBool[i - 1] = data[6];
                string boolLowercase = data[6].ToLower();

                Enum.TryParse(data[1], out ComplaintType complaintType);

                Student complaintCreator = app.GetStudentById(Convert.ToInt16(data[4]));

                app.AddComplaint(new Complaint(data[2], data[3], peopleInvolved, Convert.ToBoolean(boolLowercase), complaintType, complaintCreator));
            }
            
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string enteredName, enteredPassword;
            bool isNameCorrect, isPasswordCorrect;

            enteredName = textBoxLoginName.Text;
            enteredPassword = textBoxLoginPassword.Text;

            isNameCorrect = false;
            isPasswordCorrect = false;

            for(int i = 0; i < userList.Count; i++)
            {
                if (string.Compare(enteredName, userList[i].Username) == 0 && string.Compare(enteredPassword, userList[i].Password) == 0)
                {
                    loggedInUser = userList[i];

                    isNameCorrect = true;
                    isPasswordCorrect = true;
                }
            }

            if (isNameCorrect == true && isPasswordCorrect == true)
            {
                app.LoggedInUser = loggedInUser;
               
                main f1 = new main(app, this);
                this.Hide();
                f1.ShowDialog();
            }
            else
            {
                MessageBox.Show("The authentication details are incorrect.");
            }
        }
        public void login_FormClosing(object sender, EventArgs e)
        {
            //try
            //{
            //    string filename = @"..\..\Data\data.xml";
            //    FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Write);
            //    List<Type> auxiliaryTypes = new List<Type>
            //        {
            //            typeof(User),
            //            typeof(Student),
            //            typeof(Admin),
            //            typeof(Complaint),
            //            typeof(Event),
            //            typeof(Activity),
            //            typeof(Task),
            //            typeof(SpecialEvent),
            //            typeof(ComplaintType),
            //            typeof(ActivityType),
            //            typeof(TaskType)
            //        };
            //    DataContractSerializer dcs = new DataContractSerializer(typeof(App), auxiliaryTypes);
            //    dcs.WriteObject(fs, app);
            //    fs.Close();
            //}
            //catch (Exception ex)
            //{ MessageBox.Show(ex.ToString()); }
        }
    }
}
