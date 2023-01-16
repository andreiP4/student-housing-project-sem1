using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Linq;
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
            string peopleInvString;
            string[] peopleInvArr = new string[peopleInvolved.Count];

            for(int i = 0; i < peopleInvolved.Count; i++)
            {
                peopleInvArr[i] = peopleInvolved[i].FirstName + " " + peopleInvolved[i].LastName;
            }
            peopleInvString = string.Join(", ", peopleInvArr);
            return type.ToString() + " ( " + comment + " ) on " + date + " creator: " + creator.FirstName  + " " + creator.LastName + " people involved: " + peopleInvString;
        }
    }
}
 