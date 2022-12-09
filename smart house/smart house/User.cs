using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smart_house
{
    public class User
    {
        private string username;
        private string password;
        private int userID;

        public User(string username, string password)
        {
            this.username = username;
            this.password = password;
        }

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

    public class Student : User
    {
        private string firstName;
        private string lastName;
        private string phone;
        private int addressID;
        private int roomNumber;

        public Student(string username, string password,string firstName, string lastName, string phone, int addressID, int roomNumber) : base(username, password)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.phone = phone;
            this.addressID = addressID;
            this.roomNumber = roomNumber;
        }

        public void UpdatePhone(string newPhone)
        {
            this.phone = newPhone;
        }

        public void AddEvent()
        {

        }

        public void AddComplaint()
        {

        }

        public void AcceptEvent()
        {

        }

        public void DeclineEvent()
        {

        }

        public Reminder[] GetReminders()
        {
            return remindersList;
        }

        public Complaint[] GetComplaints()
        {
            return complaintsList;
        }

        public Event[] GetEvents()
        {
            return eventsList;
        }
    }

    public class Admin : User
    {
        private string adminName;

        public Admin(string username, string password, string adminName) : base(username, password)
        {
            this.adminName = adminName;
        }

        public void ChangeHouseOverview()
        {

        }

        public void AddStudent(Student student)
        {

        }

        public void AddSpecialEvent(Event event)
        {

        }

        //?
        public void DeleteComplaint(Complaint complaint)
        {

        }
        //
    
        public void DeleteSpecialEvent(Event event)
        {

        }

        public void DeleteStudent(Student student)
        {

        }
    }
}
