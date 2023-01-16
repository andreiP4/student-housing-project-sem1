using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smart_house
{
    [DataContract]
    public class Task
    {
        [DataMember] private static int taskIDSeeder = 1;
        [DataMember] private int taskID;
        [DataMember] private string name;
        [DataMember] private string description;
        [DataMember] private string date;
        [DataMember] private TaskType type;
        [DataMember] private Student assignedStudent;

        public Task()
        {
        }

        public int TaskID
        {
            get => taskID;
            set => taskID = value;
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

        public TaskType Type
        {
            get => type;
            set => type = value;
        }

        public Student AssignedStudent
        {
            get => assignedStudent;
            set => assignedStudent = value;
        }

        public string GetInfo()
        {
            string info = Name + "\n" + Description + "\n" + Date + "\n" + Type.ToString() + "\n" + AssignedStudent.FirstName + " " + AssignedStudent.LastName;
            return info;
        }
    }
}
