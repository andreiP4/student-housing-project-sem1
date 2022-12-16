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
    public partial class adminComp : Form
    {
        private App app;
        public adminComp()
        {
            InitializeComponent();
        }

        private void backAdmin_Click(object sender, EventArgs e)
        {
            complaints f4 = new complaints(app);
            this.Hide();
            f4.Show();
        }

        private void enterAdmin_Click(object sender, EventArgs e)
        {
            main f1 = new main(app);
            this.Hide();
            f1.Show();
        }
    }
}
