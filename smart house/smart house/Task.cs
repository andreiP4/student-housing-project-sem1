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
            taskID = taskIDSeeder;
            taskIDSeeder++;
        }
        public Task(string name, string description, string date, Student assignedStudent, TaskType type)
        {
            this.name = name;
            this.description = description;
            this.date = date;
            this.assignedStudent = assignedStudent;
            this.type = type;
            this.taskID = taskIDSeeder;
            taskIDSeeder++;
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
