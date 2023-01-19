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
        [DataMember] private string name;
        [DataMember] private string description;
        [DataMember] private string date;
        [DataMember] private TaskType type;
        [DataMember] private Student assignedStudent;

        public Task()
        {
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
            string info = "Task\n\nName: " + Name + "\n" + "Date: " + Date + "\n" + "Type: " + Type.ToString() + "\n" + "Assigned student: " + AssignedStudent.FirstName + " " + AssignedStudent.LastName + "\nDescription: " + Description;
            return info;
        }
    }
}
