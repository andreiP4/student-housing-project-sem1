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
        User loggedInUser;
        App app = new App();
        
        private bool programRan = false;
        private bool openedManager;
        public login(App app, bool openedManager)
        {
            InitializeComponent();
            this.app = app;
            this.openedManager = openedManager;


            //if (programRan)
            //{
            //    try
            //    {
            //        string filename = @"..\..\Data\data.xml";
            //        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
            //        XmlDictionaryReader reader = XmlDictionaryReader.CreateTextReader(fs, new XmlDictionaryReaderQuotas());
            //        List<Type> auxiliaryTypes = new List<Type>
            //            {
            //                typeof(User),
            //                typeof(Student),
            //                typeof(Admin),
            //                typeof(Complaint),
            //                typeof(Event),
            //                typeof(Activity),
            //                typeof(Task),
            //                typeof(SpecialEvent),
            //                typeof(ComplaintType),
            //                typeof(ActivityType),
            //                typeof(TaskType)
            //            };
            //        DataContractSerializer dcs = new DataContractSerializer(typeof(App), auxiliaryTypes);
            //        app = (App)dcs.ReadObject(reader);
            //        fs.Close();
            //    }
            //    catch (Exception ex)
            //    { MessageBox.Show(ex.ToString()); }
            //}
            //else programRan = true;

            if (!openedManager)
            { 
                var PATHstudents = Path.Combine(Directory.GetCurrentDirectory(), "Student.csv");

                var lineStudents = File.ReadAllLines(PATHstudents);
                for (var i = 1; i < lineStudents.Length; i += 1)
                {
                    var line = lineStudents[i];
                    IList<string> data = line.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);

                    app.AddUser(new User(data[1], data[2]));

                    app.AddStudent(data[1], data[2], data[3], data[4], data[5], data[6], data[7]);
                }


                var PATHcomplaints = Path.Combine(Directory.GetCurrentDirectory(), "Complaints.csv");
                var linesComplaints = File.ReadAllLines(PATHcomplaints);

                string[] testListBool = new string[linesComplaints.Length];

                for (var i = 1; i < linesComplaints.Length; i += 1)
                {
                    var line = linesComplaints[i];
                    IList<string> data = line.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);

                    List<string> peopleInvolvedIds = data[5].Split(',').ToList();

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
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string enteredName, enteredPassword;
            bool isNameCorrect, isPasswordCorrect;

            enteredName = textBoxLoginName.Text;
            enteredPassword = textBoxLoginPassword.Text;

            isNameCorrect = false;
            isPasswordCorrect = false;
            if (enteredName == "mgr" && enteredPassword == "123")
            {
                openedManager = true;
                UserManager mgr = new UserManager(app, this);
                this.Hide();
                mgr.ShowDialog();
                this.Close();
            }
            else
            {
                foreach (User user in app.Users)
                {
                    if (string.Compare(enteredName, user.Username) == 0 && string.Compare(enteredPassword, user.Password) == 0)
                    {
                        loggedInUser = user;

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
