using OpenTK.Graphics.OpenGL;
using System.Drawing;

namespace ConsoleApp
{
    class Grid
    {
        private readonly Color colorisation;
        private bool visibility;

        private readonly Color GRIDCOLOR = Color.WhiteSmoke;
        private const int GRIDSTEP = 10;
        private const int UNITS = 50;
        private const int POINT_OFFSET = GRIDSTEP * UNITS;
        private const int MICRO_OFFSET = 1;

        // Inițializează grid-ul cu setări implicite
        public Grid()
        {
            colorisation = GRIDCOLOR;
            visibility = true;
        }

        // Activează vizibilitatea grid-ului
        public void Show()
        {
            visibility = true;
        }

        // Dezactivează vizibilitatea grid-ului
        public void Hide()
        {
            visibility = false;
        }

        // Comută vizibilitatea grid-ului
        public void ToggleVisibility()
        {
            visibility = !visibility;
        }

        // Desenează grid-ul pe planul XZ
        public void Draw()
        {
            if (visibility)
            {
                GL.Begin(PrimitiveType.Lines);
                GL.Color3(colorisation);
                for (int i = -1 * GRIDSTEP * UNITS; i <= GRIDSTEP * UNITS; i += GRIDSTEP)
                {
                    GL.Vertex3(i + MICRO_OFFSET, 0, POINT_OFFSET);
                    GL.Vertex3(i + MICRO_OFFSET, 0, -1 * POINT_OFFSET);

                    GL.Vertex3(POINT_OFFSET, 0, i + MICRO_OFFSET);
                    GL.Vertex3(-1 * POINT_OFFSET, 0, i + MICRO_OFFSET);
                }
                GL.End();
            }
        }
    }
}