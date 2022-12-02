using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace smart_house
{
    public partial class complaints : Form
    {
        public complaints()
        {
            InitializeComponent();
        }

        private void buttonComplaintsMain_Click(object sender, EventArgs e)
        {
            main f1 = new main();
            f1.Show();
        }

        private void buttonComplaintsRules_Click(object sender, EventArgs e)
        {
            rules f2 = new rules();
            f2.Show();
        }

        private void buttonComplaintsSchedule_Click(object sender, EventArgs e)
        {
            schedule f3 = new schedule();
            f3.Show();
        }
    }
}
