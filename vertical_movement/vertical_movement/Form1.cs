using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace vertical_movement
{
    public partial class Form1 : Form
    {
        List<Form> blocks = new List<Form>();
        List<int> directions = new List<int>();
        int counter = 0;
        int yOldU, yOldD;
        int directionUp = 1;
        public Form1()
        {
            InitializeComponent();
            this.MouseDown += Form1_MouseDown;
            this.KeyDown += Form1_KeyDown;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            for (int i = 0; i < blocks.Count; i++)
            {
                Form ptrav = blocks[i];
                if (i % 2 == 0)
                {
                    if (directions[i] == 0)
                        ptrav.Location = new Point(ptrav.Location.X, ptrav.Location.Y + 10);
                    else
                        ptrav.Location = new Point(ptrav.Location.X, ptrav.Location.Y - 10);

                    if (ptrav.Location.Y >= yOldU)
                        directions[i] = 1;
                    else if (ptrav.Location.Y <= yOldU - 50)
                        directions[i] = 0;
                }
                else
                {
                    if (directions[i] == 0)
                        ptrav.Location = new Point(ptrav.Location.X, ptrav.Location.Y - 10);
                    
                    else
                        ptrav.Location = new Point(ptrav.Location.X, ptrav.Location.Y + 10);

                    if (ptrav.Location.Y >= yOldU + 50)
                        directions[i] = 0;
                    else if (ptrav.Location.Y <= yOldU)
                        directions[i] = 1;
                }
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            Form pnn = new Form();
            pnn.Show();
            pnn.Size = new Size(150, 100);
            pnn.BackColor = Color.Red;
            pnn.Location = new Point(50 * (counter*3), 50);
            if(blocks.Count > 2)
            {
                yOldU = blocks[0].Location.Y;
                yOldD = blocks[1].Location.Y;
            }
            counter++;
            blocks.Add(pnn);
            directions.Add(1);
        }

    }
}
