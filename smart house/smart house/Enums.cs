using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace smart_house
{
    [DataContract]
    public enum ComplaintType
    {
        [EnumMember]
        Noise,
        [EnumMember]
        Garbage,
        [EnumMember]
        Cleaning,
        [EnumMember]
        Groceries,
        [EnumMember]
        Other
    }
    [DataContract]
    public enum ActivityType
    {
        [EnumMember]
        Party,
        [EnumMember]
        Picnic,
        [EnumMember]
        Hangout,
        [EnumMember]
        Lunch,
        [EnumMember]
        Dinner,
        [EnumMember]
        MovieNight,
        [EnumMember]
        GamingSession,
        [EnumMember]
        Other
    }
    [DataContract]
    public enum TaskType
    {
        [EnumMember]
        Groceries,
        [EnumMember]
        Garbage,
        [EnumMember]
        Cleaning,
        [EnumMember]
        Dishes,
        [EnumMember]
        WateringPlants,
        [EnumMember]
        Party,
        [EnumMember]
        Noice,
        [EnumMember]
        Other
    }

}
