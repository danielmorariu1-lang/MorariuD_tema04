using OpenTK;
using OpenTK.Graphics.OpenGL;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    class Axes
    {
        private bool myVisibility;

        private const int AXIS_LENGTH = 75;

        public Axes()
        {
            myVisibility = true;
        }

        // Deseneaza sistemul de axe X, Y, Z cu culori diferite
        public void Draw()
        {
            if (myVisibility)
            {
                GL.LineWidth(1.0f);

                GL.Begin(PrimitiveType.Lines);
                GL.Color3(Color.Red);
                GL.Vertex3(0, 0, 0);
                GL.Vertex3(AXIS_LENGTH, 0, 0);
                GL.Color3(Color.ForestGreen);
                GL.Vertex3(0, 0, 0);
                GL.Vertex3(0, AXIS_LENGTH, 0);
                GL.Color3(Color.RoyalBlue);
                GL.Vertex3(0, 0, 0);
                GL.Vertex3(0, 0, AXIS_LENGTH);
                GL.End();
            }
        }

        // Activeaza vizibilitatea axelor
        public void Show()
        {
            myVisibility = true;
        }

        // Dezactiveaza vizibilitatea axelor
        public void Hide()
        {
            myVisibility = false;
        }

        // Comută vizibilitatea axelor
        public void ToggleVisibility()
        {
            myVisibility = !myVisibility;
        }
    }
}