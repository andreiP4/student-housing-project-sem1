using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using System.Xml.Linq;
using System.Runtime.Serialization;
using System.Runtime.Remoting.Messaging;
using System.IO;
using System.Xml;

namespace smart_house
{
    [DataContract]
    public class App
    {
        [DataMember]
        private List<User> users;
        [DataMember]
        private List<Student> students;
        [DataMember]
        private List<Admin> admins;
        [DataMember]
        private List<Complaint> complaints;
        [DataMember]
        private List<Activity> activities;
        [DataMember]
        private List<Task> tasks;
        [DataMember]
        private List<SpecialEvent> specialEvents;
        [DataMember]
        private int studentIDSeeder;
        [DataMember]
        private int adminIDSeeder;
        [DataMember]
        private int complaintIDSeeder;
        [DataMember]
        private int activityIDSeeder;
        [DataMember]
        private int taskIDSeeder;
        [DataMember]
        private int specialEventIDSeeder;
        [DataMember]
        private User loggedInUser;

        

        public App()
        {
            this.studentIDSeeder = 0;
            this.adminIDSeeder = 0;
            this.complaintIDSeeder = 0;
            this.activityIDSeeder = 0;
            this.taskIDSeeder = 0;
            this.specialEventIDSeeder = 0;

            this.users = new List<User>();
            this.students = new List<Student>();
            this.admins = new List<Admin>();
            this.complaints = new List<Complaint>();
            this.activities = new List<Activity>();
            this.tasks = new List<Task>();
            this.specialEvents = new List<SpecialEvent>();
        }

        public List<User> Users
        {
            get { return users; }
        }

        public List<Student> Students
        {
            get { return this.students; }
            set { this.students = value; }
        }

        public User LoggedInUser
        {
            get { return loggedInUser; }
            set { loggedInUser = value; }
        }

        public Student GetStudent(User user)
        {
            foreach (Student s in students)
            {
                if (s.Username == user.Username)
                {
                    return s;
                } 
            }
            

            return null;
        }

        public List<Complaint> GetComplaintsById(List<int> ids)
        {
            List<Complaint> complaintsFinalList = new List<Complaint>();

            foreach(var complaint in complaints)
            {
                for (int i = 0; i <= ids.Count; i = i++)
                {
                    if (complaint.Id == ids[i])
                    {
                        complaintsFinalList.Add(complaint);
                    }
                }
            }

            return complaintsFinalList;
        }


        //user management

        public void AddUser(User user)
        {
            users.Add(user);
        }

        #region student management

        //public void AddStudent(string username, string password, string firstName, string lastName, string phone, string addressID, string roomNumber)
        //{
        //    Student student = new Student(username, password, firstName, lastName, phone, addressID, roomNumber);
        //    students.Add(student);
        //}
        public void AddStudent(Student student)
        {
            students.Add(student);
        }

        public void RemoveStudent(int studentID)
        {
            bool removed = false;
            foreach (Student s in students)
            {
                if (s.GetStudentID() == studentID)
                {
                    students.Remove(s);
                    removed = true;
                }
            }
            if (!removed)
            {
                MessageBox.Show("Student not found!");
            }
        }

        
        public Student GetStudentById(int id)
        {
            List<Student> studentsFinalList = new List<Student>();

            foreach (var student in students)
            {
                if (student.StudentId == id)
                {
                    studentsFinalList.Add(student);
                }
            }

            Student finalStudent = studentsFinalList[0];

            return finalStudent;
            
        }
        #endregion
        #region admin management

        public void AddAdmin(string username, string password, string adminName)
        {
            Admin admin = new Admin(adminIDSeeder, username, password, adminName);
            admins.Add(admin);
            adminIDSeeder++;
        }

        public void RemoveAdmin(int adminID)
        {
            bool removed = false;
            foreach (Admin a in admins)
            {
                if (a.GetAdminID() == adminID)
                {
                    admins.Remove(a);
                    removed = true;
                }
            }
            if (!removed)
            {
                MessageBox.Show("Admin not found!");
            }
        }

        #endregion
        #region complaint management

        public void AddComplaint(Complaint complaint)
        {
            complaints.Add(complaint);
            complaint.ComplaintCreator.AddCreatedComplaint(complaint);
            foreach(var student in complaint.PeopleInvolved)
            {
                student.ReceiveComplaint(complaint);
            }
        }

        //public void AddComplaint(Student complainer, string date, string comment, List<Student> peopleInvolved, bool anonymity, ComplaintType type)
        //{
        //    Complaint c = new Complaint(complaintIDSeeder, complainer, date, comment, peopleInvolved, anonymity, type);
        //    complaints.Add(c);
        //    complaintIDSeeder++;
        //}

        //public void RemoveComplaint(int complaintID)
        //{
        //    bool removed = false;
        //    foreach (Complaint c in complaints)
        //    {
        //        if (c.GetComplaintID() == complaintID)
        //        {
        //            complaints.Remove(c);
        //            removed = true;
        //        }
        //    }
        //    if (!removed)
        //    {
        //        MessageBox.Show("Complaint not found!");
        //    }
        //}

        #endregion
        #region activity management

        //public void AddActivity(string name, string description, string date, string time, User creator, List<Student> participants, ActivityType type)
        //{
        //    Activity a = new Activity(activityIDSeeder, name, description, date, time, creator, participants, type);
        //    activities.Add(a);
        //    activityIDSeeder++;
        //}

        //public void RemoveActivity(int activityID)
        //{
        //    bool removed = false;
        //    foreach (Activity a in activities)
        //    {
        //        if (a.GetActivityID() == activityID)
        //        {
        //            activities.Remove(a);
        //            removed = true;
        //        }
        //    }
        //    if (!removed)
        //    {
        //        MessageBox.Show("Activity not found!");
        //    }
        //}

        #endregion
        #region task management

        //public void AddTask(string name, string description, string date, string time, User creator, User assignedUser, TaskType type)
        //{
        //    Task t = new Task(taskIDSeeder, name, description, date, time, creator, assignedUser, type);
        //    tasks.Add(t);
        //    taskIDSeeder++;
        //}

        //public void RemoveTask(int taskID)
        //{
        //    bool removed = false;
        //    foreach (Task t in tasks)
        //    {
        //        if (t.GetTaskID() == taskID)
        //        {
        //            tasks.Remove(t);
        //            removed = true;
        //        }
        //    }
        //    if (!removed)
        //    {
        //        MessageBox.Show("Task not found!");
        //    }
        //}

        #endregion
        #region specialEvent management

        //public void AddSpecialEvent(string name, string description, string date, string time, User creator, string type)
        //{
        //    SpecialEvent s = new SpecialEvent(specialEventIDSeeder, name, description, date, time, creator, type);
        //    specialEvents.Add(s);
        //    specialEventIDSeeder++;
        //}

        //public void RemoveSpecialEvent(int specialEventID)
        //{
        //    bool removed = false;
        //    foreach (SpecialEvent s in specialEvents)
        //    {
        //        if (s.GetSpecialEventID() == specialEventID)
        //        {
        //            specialEvents.Remove(s);
        //            removed = true;
        //        }
        //    }
        //    if (!removed)
        //    {
        //        MessageBox.Show("Special event not found!");
        //    }
        //}

        #endregion

        //public void SerializeData()
        //{
        //    try
        //    {
        //        string filename = @"..\..\Data\data.xml";
        //        FileStream fs = new FileStream(filename, FileMode.OpenOrCreate, FileAccess.Write);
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
        //        dcs.WriteObject(fs, this);
        //    }
        //    catch (Exception ex)
        //    { MessageBox.Show(ex.ToString()); }
        //}

        //public void DeserializeData()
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
        //         = (App)dcs.ReadObject(reader);
        //    }
        //    catch (Exception ex)
        //    { MessageBox.Show(ex.ToString()); }
        //}
    //}
    }
}
