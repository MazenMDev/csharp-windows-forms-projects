using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace moving_in_path
{
    public partial class Form1 : Form
    {
        List<Form> blocks = new List<Form>();
        int direction = 0;
        // 0 Left
        // 1 Up
        // 2 Right 
        // 3 Down
        bool blockOne = true;
        public Form1()
        {
            InitializeComponent();
            this.MouseDown += Form1_MouseDown;
            this.KeyDown += Form1_KeyDown;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                Form ptrav = blocks[2];
                this.Text = "Ptrav: " + ptrav.Location.X + " " + ptrav.Location.Y;
                if (ptrav.Location.X <= blocks[0].Location.X - 150 && direction == 0 && blockOne)
                {
                    direction = 1;
                }
                else if (ptrav.Location.Y <= blocks[0].Location.Y - 95 && direction == 1 && blockOne)
                {
                   direction = 2;
                }
                else if (ptrav.Location.X >= blocks[0].Location.X + 145 && direction == 2 && blockOne)
                {
                    direction = 3;
                }
                else if (ptrav.Location.Y >= blocks[0].Location.Y + 600 && direction == 3 && blockOne)
                {
                    blockOne = false;
                    direction = 2;
                }
                else if (ptrav.Location.X >= blocks[1].Location.X + 150 && direction == 2 && !blockOne)
                {
                    direction = 1;
                }
                else if (ptrav.Location.Y <= blocks[1].Location.Y - 200 && direction == 1 && !blockOne)
                {
                    direction = 0;
                    blockOne = true;
                }

                if (direction == 2) // move right
                    ptrav.Location = new Point(ptrav.Location.X + 10, ptrav.Location.Y);
                else if (direction == 0) // move left
                    ptrav.Location = new Point(ptrav.Location.X - 10, ptrav.Location.Y);
                else if (direction == 1) // move up
                    ptrav.Location = new Point(ptrav.Location.X, ptrav.Location.Y - 10);
                else if (direction == 3) // move down
                    ptrav.Location = new Point(ptrav.Location.X, ptrav.Location.Y + 10);
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            for(int i=0; i<3; i++)
            {
                Form pnn = new Form();
            
                pnn.Show();
                pnn.BackColor = Color.Red;
                pnn.Size = new Size(150, 100);
                if (i == 0)
                    pnn.Location = new Point(200, 100);
                else if(i == 1)
                    pnn.Location = new Point(500, 600);
                else if (i == 2)
                {
                    pnn.Location = new Point(350, 400);
                    pnn.BackColor = Color.Blue;
                }
                blocks.Add(pnn);
            }
        }
    }
}
