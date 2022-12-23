using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace smart_house
{
    [DataContract]
    public class Event
    {
        [DataMember]
        private int eventID;
        [DataMember]
        private string name;
        [DataMember]
        private string description;
        [DataMember]
        private string date;
        [DataMember]
        private string time;


        public string Name { get { return name; } }

        public Event(string name, string description, string date, string time)
        {
            this.name = name;
            this.description = description;
            this.date = date;
            this.time = time;
        }

        public int GetEventID()
        {
            return eventID;
        }
    }
    [DataContract]
    public class Activity : Event
    {
        [DataMember]
        private List<Student> participants;
        [DataMember]
        private ActivityType type;
        [DataMember]
        private int activityId;
        [DataMember]
        private static int activityIdSeeder = 1;

        public Activity(string name, string description, string date, string time, List<Student> participants, ActivityType type) : base(name, description, date, time)
        {
            this.activityId = activityIdSeeder;
            this.participants = participants;
            this.type = type;
            activityIdSeeder++;
        }

        public List<Student> Participants { get { return participants; } }
        
        public int GetActivityID()
        {
            return GetEventID();
        }
    }
    [DataContract]
    public class Task : Event
    {
        [DataMember]
        private User assignedUser;
        [DataMember]
        private TaskType type;
        public Task(int eventID, string name, string description, string date, string time, User assignedUser, TaskType type) : base(name, description, date, time)
        {
            this.assignedUser = assignedUser;
            this.type = type;
        }

        public int GetTaskID()
        {
            return GetEventID();
        }
    }
    [DataContract]
    public class SpecialEvent : Event
    {
        [DataMember]
        private string type;
        public SpecialEvent(int eventID, string name, string description, string date, string time, string type) : base(name, description, date, time)
        {
            this.type = type;
        }

        public int GetSpecialEventID()
        {
            return GetEventID();
        }
    }
}
