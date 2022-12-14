using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Drawing;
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
        public string Username { get { return username; } }
        public string Password { get { return password; } }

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

        public Student(string username, string password, string firstName, string lastName, string phone, int addressID, int roomNumber) : base(username, password)
        {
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

        //public Reminder[] GetReminders()
        //        {
        //            return reminderslist;
        //        }

        //        public complaint[] getcomplaints()
        //        {
        //            return complaintslist;
        //        }

        //        public event[] getevents()
        //        {
        //            return eventslist;
        //        }
        //    }

        //    public class admin : user
        //    {
        //        private string adminname;

        //        public admin(string username, string password, string adminname) : base(username, password)
        //        {
        //            this.adminname = adminname;
        //        }

        //        public void changehouseoverview()
        //        {

        //        }

        //        public void addstudent(student student)
        //        {

        //        }

        //        public void addspecialevent(event event)
        //        {

        //        }

        //        //?
        //        public void deletecomplaint(complaint complaint)
        //        {

//<<<<<<< HEAD
        //}
        //
    
//        public void DeleteSpecialEvent(Event event)
//        {
//=======
        //        }
        //        //

        //        public void deletespecialevent(event event)
        //        {
//>>>>>>> 9b133774ed5f2e9c8665c98427f0e28a0f84d049

        //        }

        //        public void deletestudent(student student)
        //        {

        //        }
        //    }
    }
}
