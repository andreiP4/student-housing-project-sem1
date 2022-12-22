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
        List<Student> studentList;
        List<User> userList;
        List<Admin> adminList;
        User loggedInUser;
        App app;

        public login()
        {
            InitializeComponent();

            try
            {
                string filename = @"..\..\Data\data.xml";
                FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
                XmlDictionaryReader reader = XmlDictionaryReader.CreateTextReader(fs, new XmlDictionaryReaderQuotas());
                List<Type> auxiliaryTypes = new List<Type>
                    {
                        typeof(User),
                        typeof(Student),
                        typeof(Admin),
                        typeof(Complaint),
                        typeof(Event),
                        typeof(Activity),
                        typeof(Task),
                        typeof(SpecialEvent),
                        typeof(ComplaintType),
                        typeof(ActivityType),
                        typeof(TaskType)
                    };
                DataContractSerializer dcs = new DataContractSerializer(typeof(App), auxiliaryTypes);
                app = (App)dcs.ReadObject(reader);
                fs.Close();
            }
            catch (Exception ex)
            { MessageBox.Show(ex.ToString()); }

            var PATH1 = Path.Combine(Directory.GetCurrentDirectory(), "Student.csv");
            var PATH2 = Path.Combine(Directory.GetCurrentDirectory(), "Admin.csv");

            adminList = new List<Admin>();
            studentList = new List<Student>();
            userList = new List<User>();

            var lines = File.ReadAllLines(PATH1);
            for (var i = 1; i < lines.Length; i += 1)
            {
                var line = lines[i];
                IList<string> data = line.Split(new string[] {","}, StringSplitOptions.RemoveEmptyEntries);

                userList.Add(new User(data[1], data[2]));
                studentList.Add(new Student(Convert.ToInt16(data[0]),userList[i - 1].Username, userList[i - 1].Password, data[3], data[4], data[5], data[6], data[7]));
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
                app = new App(loggedInUser);
                for (int i = 0; i < studentList.Count; i++)
                {
                    app.AddStudent(studentList[i]);
                }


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
            try
            {
                string filename = @"..\..\Data\data.xml";
                FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Write);
                List<Type> auxiliaryTypes = new List<Type>
                    {
                        typeof(User),
                        typeof(Student),
                        typeof(Admin),
                        typeof(Complaint),
                        typeof(Event),
                        typeof(Activity),
                        typeof(Task),
                        typeof(SpecialEvent),
                        typeof(ComplaintType),
                        typeof(ActivityType),
                        typeof(TaskType)
                    };
                DataContractSerializer dcs = new DataContractSerializer(typeof(App), auxiliaryTypes);
                dcs.WriteObject(fs, app);
                fs.Close();
            }
            catch (Exception ex)
            { MessageBox.Show(ex.ToString()); }
        }
    }
}
