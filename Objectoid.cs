using OpenTK;
using OpenTK.Graphics.OpenGL;
using System;
using System.Drawing;

namespace ConsoleApp
{
    /// <summary>
    /// Cub colorat care poate „cadea" sub actiunea gravitatiei pana la sol (Y = size/2).
    /// </summary>
    class Objectoid
    {
        private static readonly Random r = new Random();

        private bool visibility;
        private Color colour;
        private Vector3 position;
        private float size;
        private float verticalSpeed;
        private bool grounded;
        private int bounceCount;
        private const int MAX_BOUNCES = 2;
        private const float BOUNCE_DAMPING = 0.4f;

        // Constructor care seteaza pozitia, dimensiunea si culoarea cubului
        public Objectoid(Vector3 position, float size, Color colour)
        {
            this.position = position;
            this.size = size;
            this.colour = colour;
            visibility = true;
            verticalSpeed = 0f;
            grounded = false;
            bounceCount = 0;
        }

        // Constructor care genereaza o culoare aleatoare pentru cub
        public Objectoid(Vector3 position, float size)
            : this(position, size, Color.FromArgb(r.Next(256), r.Next(256), r.Next(256))) { }

        // Constructor implicit care plaseaza cubul la pozitia standard
        public Objectoid() : this(new Vector3(0f, 50f, 0f), 6f) { }

        // Comuta vizibilitatea cubului
        public void ToggleVisibility() => visibility = !visibility;

        // Ascunde cubul
        public void Hide() => visibility = false;

        // Afiseaza cubul
        public void Show() => visibility = true;

        // Actualizeaza pozitia cubului aplicand gravitatia si efectul de rebound
        public void Update(float deltaTime, bool gravityOn)
        {
            if (!gravityOn) return;

            float groundY = size / 2f;

            if (!grounded)
            {
                float gravity = -30f;
                verticalSpeed += gravity * deltaTime;
                position.Y += verticalSpeed * deltaTime;

                if (position.Y <= groundY)
                {
                    position.Y = groundY;
                    
                    if (bounceCount < MAX_BOUNCES && Math.Abs(verticalSpeed) > 2f)
                    {
                        verticalSpeed = -verticalSpeed * BOUNCE_DAMPING;
                        bounceCount++;
                    }
                    else
                    {
                        verticalSpeed = 0f;
                        grounded = true;
                    }
                }
            }
        }

        // Deseneaza cubul in pozitia curenta folosind primitive OpenGL
        public void Draw()
        {
            if (!visibility) return;
            float s = size / 2f;

            GL.PushMatrix();
            GL.Translate(position);
            GL.Color3(colour);

            GL.Begin(PrimitiveType.Quads);

            GL.Normal3(0f, 1f, 0f);
            GL.Vertex3(-s, +s, -s); GL.Vertex3(+s, +s, -s);
            GL.Vertex3(+s, +s, +s); GL.Vertex3(-s, +s, +s);
            GL.Normal3(0f, -1f, 0f);
            GL.Vertex3(-s, -s, +s); GL.Vertex3(+s, -s, +s);
            GL.Vertex3(+s, -s, -s); GL.Vertex3(-s, -s, -s);
            GL.Normal3(0f, 0f, 1f);
            GL.Vertex3(-s, -s, +s); GL.Vertex3(-s, +s, +s);
            GL.Vertex3(+s, +s, +s); GL.Vertex3(+s, -s, +s);
            GL.Normal3(0f, 0f, -1f);
            GL.Vertex3(+s, -s, -s); GL.Vertex3(+s, +s, -s);
            GL.Vertex3(-s, +s, -s); GL.Vertex3(-s, -s, -s);
            GL.Normal3(-1f, 0f, 0f);
            GL.Vertex3(-s, -s, -s); GL.Vertex3(-s, +s, -s);
            GL.Vertex3(-s, +s, +s); GL.Vertex3(-s, -s, +s);
            GL.Normal3(1f, 0f, 0f);
            GL.Vertex3(+s, -s, +s); GL.Vertex3(+s, +s, +s);
            GL.Vertex3(+s, +s, -s); GL.Vertex3(+s, -s, -s);

            GL.End();
            GL.PopMatrix();
        }
    }
}
