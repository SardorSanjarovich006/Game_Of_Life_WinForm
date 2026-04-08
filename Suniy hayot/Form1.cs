using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Suniy_hayot
{
    public partial class Form1 : Form
    {
        int rows = 20;
        int cols = 20;
        bool[,] grid;
        bool[,] nextGrid;
        int cellSize = 20;
        public Form1()
        {
            InitializeComponent();
            grid = new bool[rows, cols];
            nextGrid = new bool[rows, cols];

            this.DoubleBuffered = true; // flicker bo‘lmasligi uchun
            this.MouseClick += Form1_MouseClick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Rectangle rect = new Rectangle(j * cellSize, i * cellSize, cellSize, cellSize);

                    if (grid[i, j])
                        g.FillRectangle(Brushes.Black, rect);
                    else
                        g.FillRectangle(Brushes.White, rect);

                    g.DrawRectangle(Pens.Gray, rect);
                }
            }
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            int row = e.Y / cellSize;
            int col = e.X / cellSize;

            if (row < rows && col < cols)
            {
                grid[row, col] = !grid[row, col];
                Invalidate();
            }
        }

        int CountNeighbors(int r, int c)
        {
            int count = 0;

            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    if (i == 0 && j == 0) continue;

                    int nr = r + i;
                    int nc = c + j;

                    if (nr >= 0 && nr < rows && nc >= 0 && nc < cols)
                    {
                        if (grid[nr, nc]) count++;
                    }
                }
            }

            return count;
        }

        void UpdateGrid()
        {
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    int neighbors = CountNeighbors(i, j);

                    if (grid[i, j])
                    {
                        // tirik
                        if (neighbors == 2 || neighbors == 3)
                            nextGrid[i, j] = true;
                        else
                            nextGrid[i, j] = false;
                    }
                    else
                    {
                        // o‘lik
                        if (neighbors == 3)
                            nextGrid[i, j] = true;
                        else
                            nextGrid[i, j] = false;
                    }
                }
            }

            // copy
            var temp = grid;
            grid = nextGrid;
            nextGrid = temp;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            UpdateGrid();
            Invalidate();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    grid[i, j] = rnd.Next(2) == 1;
                }
            }
            Invalidate();   
        }
    }
}
