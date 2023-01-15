using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smart_house
{
    [DataContract]
    public class Admin
    {
        [DataMember] private static int adminIDSeeder = 1;
        [DataMember] private string username;
        [DataMember] private string password;
        [DataMember] private int adminID;

        public Admin()
        {
        }

        public string Username
        {
            get => username;
            set => username = value;
        }

        public string Password
        {
            get => password;
            set => password = value;
        }

        public int AdminID
        {
            get => adminID;
            set => adminID = value;
        }

        public int AdminIDSeeder
        {
            get => adminIDSeeder;
            set => adminIDSeeder = value;
        }
    }
}
