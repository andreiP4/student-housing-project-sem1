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
            string info = "Complaint\n\nDate: " + Date + "\nType: " + Type.ToString() + "\n";

            if (Anonymity)
                info = info + "Creator: Anonymous" + "\n";
            else info = info + "Creator: " + Creator.FirstName + " " + Creator.LastName + "\n";

            info = info + "Comment: " + Comment;
            return info;
        }

        public string GetAdminInfo()
        {
            string info = "Complaint\n\nDate: " + Date + "\nType: " + Type.ToString() + "\n";

            if (Anonymity)
                info = info + "Creator: Anonymous" + "\n";
            else info = info + "Creator: " + Creator.FirstName + " " + Creator.LastName + "\nPeople involved: " + peopleInvolved[0].FirstName + " " + peopleInvolved[0].LastName;

            for (int i = 1; i < peopleInvolved.Count; i++)
            {
                info = info + ", " + peopleInvolved[i].FirstName + " " + peopleInvolved[i].LastName;
            }
            
            info = info + "\nComment: " + Comment;
            return info;
        }
    }
}
 