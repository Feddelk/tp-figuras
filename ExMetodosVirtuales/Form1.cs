using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Figuras
{
    public partial class Form1 : Form
    {
        Figura[] figuras;

        public Form1()
        {
            InitializeComponent();
            int[] factores = { 1, 2, 3 };
            figuras = new Figura[3] 
            {
                new Circulo(20 * factores[0]),
                new Rectangulo(25 * factores[1], 35 * factores[1]),
                new Cuadrado(30 * factores[2]),
            };

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Graphics gr = pictureBox1.CreateGraphics();
            Random rnd = new Random();
            for (int i = 0; i < figuras.Length; i++)
            {
                int r, g, b;
                do
                {
                    r = rnd.Next(256);
                    g = rnd.Next(256);
                    b = rnd.Next(256);
                } while (0.2126 * r + 0.7152 * g + 0.0722 * b > 200);
                figuras[i].ColorFigura = Color.FromArgb(r, g, b);
                Pen pen = new Pen(figuras[i].ColorFigura);
                figuras[i].Dibujar(pen, gr, i * 100, 50);
            }

        }
    }
}
