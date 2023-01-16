using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace smart_house
{
    [DataContract]
    public class Complaint
    {
        [DataMember] private static int complaintIDSeeder = 1;
        [DataMember] private int complaintID;
        [DataMember] private string comment;
        [DataMember] private string date;
        [DataMember] private bool anonymity;
        [DataMember] private bool toAdmin;
        [DataMember] private ComplaintType type;
        [DataMember] private Student creator;
        [DataMember] private List<Student> peopleInvolved = new List<Student>();

        public Complaint()
        {
        }

        public int ComplaintID
        {
            get => complaintID;
            set => complaintID = value;
        }

        public int ComplaintIDSeeder
        {
            get => complaintIDSeeder;
            set => complaintIDSeeder = value;
        }

        public string Comment
        { 
            get => comment; 
            set => comment = value;
        }

        public string Date
        {
            get => date;
            set => date = value;
        }

        public bool Anonymity
        {
            get => anonymity; 
            set => anonymity = value;
        }

        public bool ToAdmin
        {
            get => toAdmin;
            set => toAdmin = value;
        }

        public ComplaintType Type
        {
            get => type;
            set => type = value;
        }

        public Student Creator
        {
            get => creator; 
            set => creator = value;
        }

        public List<Student> PeopleInvolved
        {
            get => peopleInvolved;
            set => peopleInvolved = value;
        }

        public string GetInfo()
        {
            string info = Type.ToString() + "\n" + Date + "\n";
            foreach (Student s in peopleInvolved)
            {
                info = info + s.FirstName + " " + s.LastName + "\n";
            }

            if (Anonymity)
                info = info + "The creator chose to stay anonymous" + "\n";
            else info = info + Creator.FirstName + " " + Creator.LastName + "\n";

            info = info + Comment;
            return info;
        }
    }
}
 