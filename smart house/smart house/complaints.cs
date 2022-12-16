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
        private App app;
        public complaints(App app)
        {
            InitializeComponent();
            this.app = app;
        }

        private void buttonComplaintsMain_Click(object sender, EventArgs e)
        {
            main f1 = new main(app);
            this.Hide();
            f1.Show();
        }

        private void buttonComplaintsRules_Click(object sender, EventArgs e)
        {
            rules f2 = new rules();
            this.Hide();
            f2.Show();
        }

        private void buttonComplaintsSchedule_Click(object sender, EventArgs e)
        {
            schedule f3 = new schedule();
            this.Hide();
            f3.Show();
        }

        private void regComp_Click(object sender, EventArgs e)
        {
            regular f5= new regular(app);
            this.Hide();
            f5.Show();
        }

        private void adminComp_Click(object sender, EventArgs e)
        {
            adminComp f6= new adminComp();  
            this.Hide();
            f6.Show();
        }

       
    }
}
