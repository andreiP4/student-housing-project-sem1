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
            string info = "Name: " + Name + "\n" + "Description: " + Description + "\n" + "Date: " + Date + "\n" + "Type: " + Type.ToString() + "\n";
            info = info + participants[0].FirstName + " " + participants[0].LastName;
            for (int i = 1; i < participants.Count; i++)
            {
                info = info + ", " + participants[i].FirstName + " " + participants[i].LastName;
            }

            return info;
        }
    }
}
