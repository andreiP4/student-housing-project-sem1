using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smart_house
{
    [DataContract]
    public class Activity
    {
        [DataMember] private static int activityIDSeeder = 1;
        [DataMember] private int activityID;
        [DataMember] private string name;
        [DataMember] private string description;
        [DataMember] private DateTime date;
        [DataMember] private ActivityType type;
        [DataMember] private List<Student> participants;

        public Activity()
        {
        }

        public int ActivityID
        {
            get => activityID;
            set => activityID = value;
        }

        public string Name
        {
            get => name;
            set => name = value;
        }

        public string Description
        {
            get => description; 
            set => description = value;
        }

        public DateTime Date
        {
            get => date; 
            set => date = value;
        }

        public ActivityType Type
        {
            get => type;
            set => type = value;
        }

        public List<Student> Participants
        {
            get => participants; 
            set => participants = value;
        }
    }
}
