using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using System.Xml.Linq;

namespace smart_house
{
    [DataContract]
    public class Activity
    {
        [DataMember] private static int activityIDSeeder = 1;
        [DataMember] private int activityID;
        [DataMember] private string name;
        [DataMember] private string description;
        [DataMember] private string date;
        [DataMember] private ActivityType type;
        [DataMember] private List<Student> participants;

        public Activity()
        {
            activityID = activityIDSeeder;
            activityIDSeeder++;
        }
        public Activity(string name, string description, string date, List<Student> participants, ActivityType type)
        {
            this.name = name;
            this.description = description;
            this.date = date;
            this.participants = participants;
            this.type = type;
            activityID = activityIDSeeder;
            activityIDSeeder++;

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

        public string Date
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

        public string GetInfo()
        {
            string info = Name + "\n" + Description + "\n" + Date + "\n" + Type.ToString() + "\n";
            foreach (Student s in participants)
            {
                info = info + s.FirstName + " " + s.LastName + "\n";
            }

            return info;
        }
    }
}
