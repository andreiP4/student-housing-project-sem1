using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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

    public class Student : User
    {
        private string firstName;
        private string lastName;
        private string phone;
        private string addressID;
        private string roomNumber;
        private int studentID;
        public Student(int studentID, string username, string password, string firstName, string lastName, string phone, string addressID, string roomNumber) : base(username, password)
        {
            this.studentID = studentID;
            this.firstName = firstName;
            this.lastName = lastName;
            this.phone = phone;
            this.addressID = addressID;
            this.roomNumber = roomNumber;
        }
        public string FirstName { get { return firstName; } }
        public string LastName { get { return lastName; } }

        public void UpdatePhone(string newPhone)
        {
            this.phone = newPhone;
        }

        public int GetStudentID()
        {
            return this.studentID;
        }

        //public void AddEvent()
        //{

        //}

        //public void AddComplaint()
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

    public class Admin : User
    {
        private string adminname;
        private int adminID;

        public Admin(int adminID, string username, string password, string adminname) : base(username, password)
        {
            this.adminID = adminID;
            this.adminname = adminname;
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
