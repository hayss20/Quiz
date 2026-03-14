using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quiz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            String[] Name = { "Kennzoe", "PJ", "Erick", "Allan", "Justine", "Kenjin", };
            foreach (String Cmates in Name)
            {
                listBox1.Items.Add(Cmates);
            }
        }
        

        private void classmates_Click(object sender, EventArgs e)
        {
            String Cm = listBox1.Text;
        }
    }
}
