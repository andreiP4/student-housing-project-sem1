//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Runtime.Serialization;
//using System.Text;
//using System.Threading.Tasks;

//namespace smart_house
//{
//    [DataContract]
//    public class Event1
//    {
//        [DataMember]
//        private int eventID;
//        [DataMember]
//        private string name;
//        [DataMember]
//        private string description;
//        [DataMember]
//        private string date;
//        [DataMember]
//        private string time;


//        public string Name { get => name; } }

//        public Event1(string name, string description, string date, string time)
//        {
//            this.name = name;
//            this.description = description;
//            this.date = date;
//            this.time = time;
//        }

//        public int GetEventID()
//        {
//            return eventID;
//        }
//    }
//    [DataContract]
//    public class Activity : Event1
//    {
//        [DataMember]
//        private List<Student> participants;
//        [DataMember]
//        private ActivityType type;
//        [DataMember]
//        private int activityId;
//        [DataMember]
//        private static int activityIdSeeder = 1;

//        public Activity(string name, string description, string date, string time, List<Student> participants, ActivityType type) : base(name, description, date, time)
//        {
//            this.activityId = activityIdSeeder;
//            this.participants = participants;
//            this.type = type;
//            activityIdSeeder++;
//        }

//        public List<Student> Participants { get => participants; } }
        
//        public int GetActivityID()
//        {
//            return GetEventID();
//        }
//    }
//    [DataContract]
//    public class Task : Event1
//    {
//        [DataMember]
//        private int id;
//        [DataMember]
//        private Student assignedStudent;
//        [DataMember]
//        private TaskType type;
//        [DataMember]
//        private Student creator;

//        // May be an issue below because I'm not putting [DataMember] with a static field:
//        private static int idSeeder = 1;

//        public Task(string name, string description, string date, string time, Student assignedStudent, TaskType type, Student creator) : base(name, description, date, time)
//        {
//            this.assignedStudent = assignedStudent;
//            this.type = type;
//            this.id = idSeeder;
//            idSeeder++;
//            this.creator = creator;
//        }

//        //public int GetTaskID()
//        //{
//        //    return GetEventID();
//        //}
//    }
//    [DataContract]
//    public class SpecialEvent : Event1
//    {
//        [DataMember]
//        private string type;
//        public SpecialEvent(int eventID, string name, string description, string date, string time, string type) : base(name, description, date, time)
//        {
//            this.type = type;
//        }

//        public int GetSpecialEventID()
//        {
//            return GetEventID();
//        }
//    }
//}
