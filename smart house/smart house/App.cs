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

        #region Student Functions
        public void AddStudent(Student s)
        {
            students.Add(s);
        }

        public void RemoveStudent(Student s)
        {
            students.Remove(s);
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

        #endregion

    }
}
