using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smart_house
{
    [DataContract]
    public class App
    {
        [DataMember] 
        private string houseRules;
        [DataMember]
        private List<Student> students = new List<Student>();
        [DataMember]
        private List<Admin> admins = new List<Admin>();
        [DataMember]
        private List<Complaint> complaints = new List<Complaint>();
        [DataMember]
        private List<Activity> activities = new List<Activity>();
        [DataMember]
        private List<Task> tasks = new List<Task>();
        [DataMember]
        private List<SpecialEvent> specialEvents = new List<SpecialEvent>();

        public App()
        {
        }

        public string HouseRules
        {
            get => houseRules;
            set => houseRules = value;
        }

        #region Student Functions
        public void AddStudent(Student s)
        {
            students.Add(s);
        }

        public void RemoveStudent(Student s)
        {
            students.Remove(s);
        }

        public List<Student> Students
        {
            get => students;
            set => students = value;
        }

        #endregion

        #region Admin Functions

        public void AddAdmin(Admin a)
        {
            admins.Add(a);
        }

        public void RemoveAdmin(Admin a)
        {
            admins.Remove(a);
        }

        public List<Admin> Admins
        {
            get => admins;
            set => admins = value;
        }

        #endregion

        #region Complaint Functions

        public void AddComplaint(Complaint c)
        {
            complaints.Add(c);
        }

        public void RemoveComplaint(Complaint c)
        {
            complaints.Remove(c);
        }

        public List<Complaint> Complaints
        {
            get => complaints;
            set => complaints = value;
        }

        #endregion

        #region Activity Functions

        public void AddActivity(Activity a)
        {
            activities.Add(a);
        }

        public void RemoveActivity(Activity a)
        {
            activities.Remove(a);
        }

        public List<Activity> Activities
        {
            get => activities;
            set => activities = value;
        }

        #endregion

        #region Task Functions

        public void AddTask(Task t)
        {
            tasks.Add(t);
        }

        public void RemoveTask(Task t)
        {
            tasks.Remove(t);
        }

        public List<Task> Tasks
        {
            get => tasks;
            set => tasks = value;
        }

        #endregion

        #region Special Event Functions

        public void AddSpecialEvent(SpecialEvent s)
        {
            specialEvents.Add(s);
        }

        public void RemoveSpecialEvent(SpecialEvent s)
        {
            specialEvents.Remove(s);
        }

        public List<SpecialEvent> SpecialEvents
        {
            get => specialEvents;
            set => specialEvents = value;
        }

        #endregion

    }
}
