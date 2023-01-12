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
        [DataMember]
        private int id;
        [DataMember]
        public string date;
        [DataMember]
        public string comment;
        [DataMember]
        private List<Student> peopleInvolved;
        [DataMember]
        private bool anonymity;
        [DataMember]
        private ComplaintType type;
        [DataMember]
        private Student complaintCreator;

        private static int idSeeder = 1;

        public Complaint(string date, string comment, List<Student> peopleInvolved, bool anonymity, ComplaintType type, Student complaintCreator)
        {
            this.id = idSeeder;
            this.date = date;
            this.comment = comment;
            this.peopleInvolved = peopleInvolved;
            this.anonymity = anonymity;
            this.type = type;
            this.complaintCreator = complaintCreator;

            idSeeder++;

        }
        public int Id { get { return id; } }
        public Student ComplaintCreator { get { return complaintCreator; } }
        public List<Student> PeopleInvolved { get { return peopleInvolved; } }
        public ComplaintType Type { get { return type; } }
        public string Date { get { return date; } }
        public bool Anonymity { get { return anonymity; } }
        public string Comment { get { return comment; } }
    }
}
