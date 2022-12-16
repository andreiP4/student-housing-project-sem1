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
        [DataMember]
        private User creator;

        public Event(int eventID, string name, string description, string date, string time, User creator)
        {
            this.eventID = eventID;
            this.name = name;
            this.description = description;
            this.date = date;
            this.time = time;
            this.creator = creator;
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
        public Activity(int eventID, string name, string description, string date, string time, User creator, List<Student> participants, ActivityType type) : base(eventID, name, description, date, time, creator)
        {
            this.participants = participants;
            this.type = type;
        }
        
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
        public Task(int eventID, string name, string description, string date, string time, User creator, User assignedUser, TaskType type) : base(eventID, name, description, date, time, creator)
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
        public SpecialEvent(int eventID, string name, string description, string date, string time, User creator, string type) : base(eventID, name, description, date, time, creator)
        {
            this.type = type;
        }

        public int GetSpecialEventID()
        {
            return GetEventID();
        }
    }
}
