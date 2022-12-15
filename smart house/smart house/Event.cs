using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smart_house
{
    public class Event
    {
        private int eventID;
        private string name;
        private string description;
        private string date;
        private string time;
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
    }

    public class Activity : Event
    {
        private List<Student> participants;
        private ActivityType type;
        public Activity(int eventID, string name, string description, string date, string time, User creator, List<Student> participants, ActivityType type) : base(eventID, name, description, date, time, creator)
        {
            this.participants = participants;
            this.type = type;
        }
    }

    public class Task : Event
    {
        private User assignedUser;
        private TaskType type;
        public Task(int eventID, string name, string description, string date, string time, User creator, User assignedUser, TaskType type) : base(eventID, name, description, date, time, creator)
        {
            this.assignedUser = assignedUser;
            this.type = type;
        }
    }

    public class SpecialEvent : Event
    {
        private string type;
        public SpecialEvent(int eventID, string name, string description, string date, string time, User creator, string type) : base(eventID, name, description, date, time, creator)
        {
            this.type = type;
        }
    }
}
