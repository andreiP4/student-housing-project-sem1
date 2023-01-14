using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Drawing;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace smart_house
{
    [DataContract]
    public class User
    {
        [DataMember]
        private string username;
        [DataMember]
        private string password;

        public User(string username, string password)
        {
            this.username = username;
            this.password = password;
        }
        public string Username { get { return username; } set { this.username = value; } }
        public string Password { get { return password; } set { this.password = value; } }

        public void ChangePassword(string newPassword)
        {
            this.password = newPassword;
        }

        public bool VerifyLogin()
        {
            if (true) return true; //authentication
            return false;
        }


    }
    [DataContract]
    public class Student : User
    {
        [DataMember]
        private string firstName;
        [DataMember]
        private string lastName;
        [DataMember]
        private string phone;
        [DataMember]
        private string addressID;
        [DataMember]
        private string roomNumber;
        [DataMember]
        private int studentID;
        //[DataMember]
        //private List<Complaint> complaintsCreated;
        //[DataMember]
        //private List<Complaint> complaintsReceived;
        //[DataMember]
        //private List<Activity> activityReceived;
        //[DataMember]
        //private List<Activity> activityCreated;
        [DataMember]
        private static int idSeeder = 1;

        public Student(string username, string password, string firstName, string lastName, string phone, string addressID, string roomNumber) : base(username, password)
        {
            this.studentID = idSeeder;
            this.firstName = firstName;
            this.lastName = lastName;
            this.phone = phone;
            this.addressID = addressID;
            this.roomNumber = roomNumber;
            //this.complaintsCreated = new List<Complaint>();
            //this.complaintsReceived = new List<Complaint>();
            //this.activityCreated = new List<Activity>();
            //this.activityReceived = new List<Activity>();

            idSeeder++;
        }
        

        public int StudentId { get { return this.studentID; } }
        public string FirstName { get { return firstName; } }
        public string LastName { get { return lastName; } }
        //public List<Complaint> ComplaintsCreated { get { return this.complaintsCreated;  } }
        //public List<Complaint> ComplaintsReceived { get { return this.complaintsReceived;  } }
        public string Phone { get { return phone; } }
        public string AddressId { get { return addressID;  } }
        public string RoomNumber { get { return roomNumber; } }

        public void UpdatePhone(string newPhone)
        {
            this.phone = newPhone;
        }

        public int GetStudentID()
        {
            return this.studentID;
        }

        //public void AddCreatedComplaint(Complaint complaint)
        //{
        //    complaintsCreated.Add(complaint);
        //}
        //public void ReceiveComplaint(Complaint complaint)
        //{
        //    complaintsReceived.Add(complaint);
        //}


        //public void AddCreatedActivity(Activity activity)
        //{
        //    activityCreated.Add(activity);
        //}
        //public void ReceiveActivity(Activity activity)
        //{
        //    activityReceived.Add(activity);
        //}


        //public void AddEvent()
        //{

        //}

        //public void AcceptEvent()
        //{

        //}

        //public void DeclineEvent()
        //{

        //}

        //public Reminder[] GetReminders()
        //{
        //    return reminderslist;
        //}

        //public complaint[] getcomplaints()
        //{
        //    return complaintslist;
        //}

        //public event[] getevents()
        //        {
        //            return eventslist;
        //        }
    }
    [DataContract]
    public class Admin : User
    {
        [DataMember]
        private int adminID;
        [DataMember]
        private static int adminIDSeeder = 1;

        public Admin(string username, string password) : base(username, password)
        {
            this.adminID = adminIDSeeder;
            adminIDSeeder++;
        }

        public int GetAdminID()
        {
            return this.adminID;
        }

        //    public void changehouseoverview()
        //    {

        //    }

        //    public void addstudent(student student)
        //    {

        //    }

        //    public void addspecialevent(event event)
        //                {

        //    }

        //
        //                public void deletecomplaint(complaint complaint)
        //    {

        //
        //    }


        //    public void DeleteSpecialEvent(Event event)
        //        {

        //
        //                }
        //                //

        //                public void deletespecialevent(event event)
        //                {
        //
        //    }

        //                public void deletestudent(student student)
        //    {

        //    }
        //}
        //
    }
}
