using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace smart_house
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            App app;

            //try
            //{
            //    string filename = "D:/data.txt";
            //    FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
            //    XmlDictionaryReader reader = XmlDictionaryReader.CreateTextReader(fs, new XmlDictionaryReaderQuotas());
            //    List<Type> auxiliaryTypes = new List<Type>
            //    {
            //        typeof(User),
            //        typeof(Student),
            //        typeof(Admin),
            //        typeof(Complaint),
            //        typeof(Event),
            //        typeof(Activity),
            //        typeof(Task),
            //        typeof(SpecialEvent),
            //        typeof(ComplaintType),
            //        typeof(ActivityType),
            //        typeof(TaskType)
            //    };
            //    DataContractSerializer dcs = new DataContractSerializer(typeof(App), auxiliaryTypes);
            //    app = (App)dcs.ReadObject(reader);
            //}
            //catch (Exception ex)
            //{ MessageBox.Show(ex.ToString()); }
        
            Application.Run(new login());
            
        }
    }
}
