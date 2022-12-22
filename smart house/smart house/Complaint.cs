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

        private static int idSeeder = 0;

        public Complaint(int complaintID, string date, string comment, List<Student> peopleInvolved, bool anonymity, ComplaintType type)
        {
            this.id = idSeeder;
            this.date = date;
            this.comment = comment;
            this.peopleInvolved = peopleInvolved;
            this.anonymity = anonymity;
            this.type = type;

            idSeeder++;
        }


        public int Id
        {
            get { return id; }
        }

    }
}
