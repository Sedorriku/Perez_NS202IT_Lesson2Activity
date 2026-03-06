using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Perez_activity2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
 
        }

        private void button1_Click(object sender, EventArgs e)
        {
           OpenFileDialog open = new OpenFileDialog();
           open.Filter = "Image Files(*.jpg; *.jpeg; *.gif; *.bmp; *.png)|*.jpg; *.jpeg; *.gif; *.bmp; *.png";

            
           if (open.ShowDialog() == DialogResult.OK)
           {
               pictureBox1.Image = new Bitmap(open.FileName);
               pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
           }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox10.Clear();
            textBox11.Clear();
            textBox12.Clear();
            textBox13.Clear();
            textBox14.Clear();
            textBox15.Clear();
            textBox16.Clear();
            textBox17.Clear();
            textBox18.Clear();
            textBox19.Clear();
            textBox21.Clear();
            textBox22.Clear();
            textBox23.Clear();
            textBox24.Clear();
            textBox25.Clear();
            textBox26.Clear();
            textBox27.Clear();
            listBox1.Items.Clear();
            listBox2.Items.Clear();
            listBox3.Items.Clear();
            listBox4.Items.Clear();
            listBox5.Items.Clear();
            listBox6.Items.Clear();
            listBox7.Items.Clear();
            listBox8.Items.Clear();
            textBox28.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox26.Text = textBox15.Text;
            textBox28.Text = textBox17.Text;
            textBox27.Text = textBox19.Text;
            listBox2.Items.Add(textBox6.Text);
            listBox3.Items.Add(textBox8.Text);
            listBox4.Items.Add(textBox7.Text);
            listBox5.Items.Add(textBox10.Text);
            listBox6.Items.Add(textBox18.Text);
            listBox7.Items.Add(textBox9.Text);
            listBox8.Items.Add(textBox11.Text);
            listBox1.Items.Add(textBox5.Text);
            //test
            MessageBox.Show("Data Submitted Successfully!");
        }
    }
    
}
