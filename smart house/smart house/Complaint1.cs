//using System;
//using System.Collections.Generic;
//using System.Runtime.Serialization;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace smart_house
//{
//    [DataContract]
//    public class Complaint1
//    {
//        [DataMember]
//        private int id;
//        [DataMember]
//        public string date;
//        [DataMember]
//        public string comment;
//        [DataMember]
//        private List<Student> peopleInvolved;
//        [DataMember]
//        private bool anonymity;
//        [DataMember]
//        private ComplaintType type;
//        [DataMember]
//        private Student complaintCreator;

//        private static int idSeeder = 1;

//        public Complaint1(string date, string comment, List<Student> peopleInvolved, bool anonymity, ComplaintType type, Student complaintCreator)
//        {
//            this.id = idSeeder;
//            this.date = date;
//            this.comment = comment;
//            this.peopleInvolved = peopleInvolved;
//            this.anonymity = anonymity;
//            this.type = type;
//            this.complaintCreator = complaintCreator;

//            idSeeder++;

//        }
//        public int Id { get => id; } }
//        public Student ComplaintCreator { get => complaintCreator; } }
//        public List<Student> PeopleInvolved { get => peopleInvolved; } }
//        public ComplaintType Type { get => type; } }
//        public string Date { get => date; } }
//        public bool Anonymity { get => anonymity; } }
//        public string Comment { get => comment; } }
//    }
//}
