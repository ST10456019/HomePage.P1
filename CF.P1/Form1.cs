using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CF.P1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Define your custom colors
            Color ivoryParchment = Color.FromArgb(0xF5, 0xF1, 0xE3);
            Color deepBurgundy = Color.FromArgb(0x4A, 0x1C, 0x2A);

            // Create rectangle area (x, y, width, height)
            Rectangle rect = new Rectangle(20, 20, 200, 100);

            // Fill with burgundy
            using (Brush burgundyBrush = new SolidBrush(deepBurgundy))
            {
                g.FillRectangle(burgundyBrush, rect);
            }

            // Draw ivory parchment border
            using (Pen ivoryPen = new Pen(ivoryParchment, 3)) // 3px border width
            {
                g.DrawRectangle(ivoryPen, rect);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
    
}
