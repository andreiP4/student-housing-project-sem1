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
    public partial class regular : Form
    {
        public regular()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void back_Click(object sender, EventArgs e)
        {
            complaints f4= new complaints();
            this.Hide();
            f4.Show();
        }

        private void enter_Click(object sender, EventArgs e)
        {
            main f1 = new main();
            this.Hide();
            f1.Show();
        }
    }
}
