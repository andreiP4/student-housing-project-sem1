using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smart_house
{
    [DataContract]
    public class SpecialEvent
    {
        [DataMember] private static int specialEventIDSeeder = 1;
        [DataMember] private int specialEventID;
        [DataMember] private string name;
        [DataMember] private string description;
        [DataMember] private string date;
        [DataMember] private string type;

        public SpecialEvent()
        {
        }

        public int SpecialEventID
        {
            get => specialEventID;
            set => specialEventID = value;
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

        public string Type
        {
            get => type;
            set => type = value;
        }

        public string GetInfo()
        {
            return name + " ( " + type + " ) " + "- " + description + " on " + date;

        }
    }
}
