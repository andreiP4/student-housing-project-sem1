using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using System.Xml;

namespace smart_house
{
    public class FileManager
    {
        private const string filepath = @"..\..\Data\data.txt";

        public App LoadData()
        {
            var info = new FileInfo(filepath);
            if (info.Length > 0)
            {
                try
                {
                    App app = new App();

                    using (FileStream fs = new FileStream(filepath, FileMode.Open, FileAccess.Read))
                    {
                        XmlDictionaryReader reader =
                            XmlDictionaryReader.CreateTextReader(fs, new XmlDictionaryReaderQuotas());
                        Type typeToSerialize = typeof(App);

                        List<Type> auxiliaryTypes = new List<Type>()
                        {
                            typeof(Student),
                            typeof(Admin),
                            typeof(Complaint),
                            typeof(Activity),
                            typeof(Task),
                            typeof(SpecialEvent),
                            typeof(ComplaintType),
                            typeof(ActivityType),
                            typeof(TaskType)
                        };

                        DataContractSerializer dcs = new DataContractSerializer(typeToSerialize, auxiliaryTypes);

                        app = (App)dcs.ReadObject(reader);

                        return app;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            return new App();
        }

        public void WriteData(App app)
        {
            try
            {
                //using (FileStream ClearFile = new FileStream(filepath, FileMode.Truncate, FileAccess.Write));
                using (FileStream fs = new FileStream(filepath, FileMode.OpenOrCreate, FileAccess.Write))
                {
                    Type typeToSerialize = typeof(App);

                    List<Type> auxiliaryTypes = new List<Type>()
                    {
                        typeof(Student),
                        typeof(Admin),
                        typeof(Complaint),
                        typeof(Activity),
                        typeof(Task),
                        typeof(SpecialEvent),
                        typeof(ComplaintType),
                        typeof(ActivityType),
                        typeof(TaskType)

                    };

                    DataContractSerializer dcs = new DataContractSerializer(typeToSerialize);
                    dcs.WriteObject(fs, app);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
