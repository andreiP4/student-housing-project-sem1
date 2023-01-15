using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smart_house
{
    [DataContract]
    public class Student
    {
        [DataMember] private static int studentIDSeeder = 1;
        [DataMember] private string username;
        [DataMember] private string password;
        [DataMember] private int studentID;
        [DataMember] private string firstName;
        [DataMember] private string lastName;
        [DataMember] private string phone;
        [DataMember] private int addressID;
        [DataMember] private int roomNumber;

        public Student()
        {
        }

        public string Username
        {
            get => username; 
            set => username = value; 
        }

        public string Password
        {
            get => password; 
            set => password = value; 
        }

        public int StudentID
        {
            get => studentID; 
            set => studentID = value; 
        }

        public string FirstName
        {
            get => firstName; 
            set => firstName = value; 
        }

        public string LastName
        {
            get => lastName; 
            set => lastName = value; 
        }

        public string Phone
        {
            get => phone;
            set => phone = value;
        }

        public int AddressID
        {
            get => addressID;
            set => addressID = value;
        }

        public int RoomNumber
        {
            get => roomNumber;
            set => roomNumber = value;
        }

        public int StudentIDSeeder
        {
            get => studentIDSeeder;
            set => studentIDSeeder = value;
        }

    }
}
