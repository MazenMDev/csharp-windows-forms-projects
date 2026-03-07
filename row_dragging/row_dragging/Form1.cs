using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace row_dragging
{
    public partial class Form1 : Form
    {
        List<Form> blocks = new List<Form>();
        int row = 0;
        int counter = 1;
        int xOld, yOld;
        bool isDrag = false;
        public Form1()
        {
            InitializeComponent();
            this.Size = new Size(300, 450);
            this.KeyDown += Form1_KeyDown;
            this.MouseDown += Form1_MouseDown;
            this.MouseMove += Form1_MouseMove;
            this.MouseUp += Form1_MouseUp;
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            xOld = -1;
            yOld = -1;
            isDrag = false;
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrag) return;

            int dx = e.X - xOld;

            int firstThird = this.Height / 3;
            int secondThird = firstThird * 2;
            this.Text = "yOld: " + yOld;
            if (yOld < firstThird)
            {
                for (int i = 0; i < 3; i++)
                    blocks[i].Location = new Point(blocks[i].Location.X + dx, blocks[i].Location.Y);
            }
            else if (yOld < secondThird)
            {
                for (int i = 3; i < 6; i++)
                    blocks[i].Location = new Point(blocks[i].Location.X + dx, blocks[i].Location.Y);
            }
            else
            {
                for (int i = 6; i < 9; i++)
                    blocks[i].Location = new Point(blocks[i].Location.X + dx, blocks[i].Location.Y);
            }

            xOld = e.X;
        }


        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            xOld = e.X;
            yOld = e.Y;
            isDrag = true;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                for(int i=0; i<9; i++)
                {
                    Form pnn = new Form();
                    pnn.Show();
                    pnn.Size = new Size(200, 150);
                    if (row == 0)
                    {
                        pnn.BackColor = Color.Blue;
                        pnn.Location = new Point(this.Location.X - pnn.Width * counter , this.Location.Y);
                    }
                    if (row == 1)
                    {
                        pnn.BackColor = Color.Red;
                        pnn.Location = new Point(this.Location.X - pnn.Width * counter , this.Location.Y + pnn.Height);
                    }
                    if (row == 2)
                    {
                        pnn.BackColor = Color.Green;
                        pnn.Location = new Point(this.Location.X - pnn.Width * counter , this.Location.Y + (pnn.Height*2));
                    }
                    counter++;
                    if (counter == 4)
                    {
                        counter = 1;
                        row++;
                    }
                    blocks.Add(pnn);
                }
            }
        }
    }
}
