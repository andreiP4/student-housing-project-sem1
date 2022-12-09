using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smart_house
{
    internal class Complaint
    {
        private int complaintID;
        private Student complainer;
        public string date;
        public string comment;
        private List<Student> peopleInvolved;
        private bool anonymity;
        private ComplaintType type;
        
        //add 4 constructors
 
        public Complaint(int complaintID, Student complainer, string date, string comment, List<Student> peopleInvolved, bool anonymity, ComplaintType type)
        {
            this.complaintID = complaintID;
            this.complainer = complainer;
            this.date = date;
            this.comment = comment;
            this.peopleInvolved = peopleInvolved;
            this.anonymity = anonymity;
            this.type = type;
        }
    }
}
