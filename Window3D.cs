using OpenTK.Graphics;
using OpenTK.Input;
using OpenTK;
using System;
using System.Collections.Generic;
using System.Drawing;
using OpenTK.Graphics.OpenGL;

namespace ConsoleApp
{
    /// <summary>
    /// Fereastra principala OpenTK: proiectie, camera, input, randare si o lista de cuburi.
    /// - G: toggle gravitatie
    /// - Click stanga: adauga cub la inaltime aleatoare
    /// - Click dreapta: curata toate cuburile
    /// </summary>
    class Window3D : GameWindow
    {
        private KeyboardState previousKeyboard;
        private MouseState previousMouse;

        private readonly Randomizer rando;
        private readonly Axes ax;
        private readonly Grid grid;
        private readonly Camera3DIsometric cam;
        private readonly List<Objectoid> objects = new List<Objectoid>();

        private bool gravityEnabled = true; // implicit gravitatia este activa
        private readonly Color DEFAULT_BKG_COLOR = Color.FromArgb(49, 50, 51);

        // Initializeaza fereastra 3D si componentele scena
        public Window3D() : base(1280, 768, new GraphicsMode(32, 24, 0, 8))
        {
            VSync = VSyncMode.On;

            rando = new Randomizer();
            ax = new Axes();
            grid = new Grid();
            cam = new Camera3DIsometric();

            DisplayHelp();
        }

        // Configureaza setarile OpenGL la incarcarea ferestrei
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            GL.Enable(EnableCap.DepthTest);
            GL.DepthFunc(DepthFunction.Less);
            GL.Hint(HintTarget.PerspectiveCorrectionHint, HintMode.Nicest);
        }

        // Recalculeaza proiectia si viewport-ul la redimensionarea ferestrei
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            GL.ClearColor(DEFAULT_BKG_COLOR);
            GL.Viewport(0, 0, Width, Height);

            Matrix4 perspectiva = Matrix4.CreatePerspectiveFieldOfView(
                MathHelper.PiOver4, (float)Width / Height, 1f, 512f);

            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref perspectiva);

            cam.SetCamera();
        }

        // Gestioneaza input-ul de la tastatura si mouse, actualizeaza logica jocului
        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            KeyboardState kb = Keyboard.GetState();
            MouseState ms = Mouse.GetState();

            if (kb[Key.Escape]) Exit();
            if (kb[Key.H] && !previousKeyboard[Key.H]) DisplayHelp();

            if (kb[Key.R] && !previousKeyboard[Key.R])
            {
                GL.ClearColor(DEFAULT_BKG_COLOR);
                ax.Show();
                grid.Show();
                objects.Clear();
                gravityEnabled = true;
            }

            if (kb[Key.K] && !previousKeyboard[Key.K]) ax.ToggleVisibility();
            if (kb[Key.B] && !previousKeyboard[Key.B]) GL.ClearColor(rando.RandomColor());
            if (kb[Key.V] && !previousKeyboard[Key.V]) grid.ToggleVisibility();
            if (kb[Key.G] && !previousKeyboard[Key.G]) gravityEnabled = !gravityEnabled;

            if (ms.LeftButton == ButtonState.Pressed && previousMouse.LeftButton == ButtonState.Released)
                AddCubeAtRandomHeight();
            if (ms.RightButton == ButtonState.Pressed && previousMouse.RightButton == ButtonState.Released)
                RemoveLastCube();
            if (ms.MiddleButton == ButtonState.Pressed && previousMouse.MiddleButton == ButtonState.Released)
                objects.Clear();

            if (kb[Key.W]) cam.MoveForward();
            if (kb[Key.S]) cam.MoveBackward();
            if (kb[Key.A]) cam.MoveLeft();
            if (kb[Key.D]) cam.MoveRight();
            if (kb[Key.Q]) cam.MoveUp();
            if (kb[Key.E]) cam.MoveDown();

            for (int i = 0; i < objects.Count; i++)
                objects[i].Update((float)e.Time, gravityEnabled);

            previousKeyboard = kb;
            previousMouse = ms;
        }

        // Randareaza toate obiectele din scena
        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            grid.Draw();
            ax.Draw();
            for (int i = 0; i < objects.Count; i++)
                objects[i].Draw();

            SwapBuffers();
        }

        // Afiseaza meniul cu instructiunile comenzilor
        private void DisplayHelp()
        {
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("           CONTROALE APLICATIE");
            Console.WriteLine("==========================================");
            Console.WriteLine();
            Console.WriteLine("ACTIUNI GENERALE:");
            Console.WriteLine("  H        - Afiseaza acest meniu");
            Console.WriteLine("  ESC      - Paraseste aplicatia");
            Console.WriteLine("  R        - Reseteaza scena completa");
            Console.WriteLine();
            Console.WriteLine("SETARI VIZUALE:");
            Console.WriteLine("  K        - Comuta vizibilitatea axelor");
            Console.WriteLine("  V        - Comuta vizibilitatea grid-ului");
            Console.WriteLine("  B        - Schimba culoarea de fundal");
            Console.WriteLine();
            Console.WriteLine("CONTROL CAMERA:");
            Console.WriteLine("  W/A/S/D  - Muta camera (inainte/stanga/inapoi/dreapta)");
            Console.WriteLine("  Q/E      - Muta camera (sus/jos)");
            Console.WriteLine();
            Console.WriteLine("GESTIUNE CUBURI:");
            Console.WriteLine("  G        - Activeaza/Dezactiveaza gravitatia");
            Console.WriteLine("  Click stanga    - Adauga cub nou");
            Console.WriteLine("  Click dreapta   - Sterge ultimul cub");
            Console.WriteLine("  Click mijlociu  - Sterge toate cuburile");
            Console.WriteLine();
            Console.WriteLine("==========================================");
        }

        // Adauga un cub nou la o pozitie si inaltime aleatoare
        private void AddCubeAtRandomHeight()
        {
            Vector3 pos = rando.Random3DPoint();
            pos.Y = rando.RandomInt(30, 110);
            float randomSize = 4f + (float)rando.RandomInt(0, 41) / 10f;
            objects.Add(new Objectoid(pos, randomSize));
        }

        // Sterge ultimul cub adaugat din lista
        private void RemoveLastCube()
        {
            if (objects.Count > 0)
            {
                objects.RemoveAt(objects.Count - 1);
                Console.WriteLine("Ultimul cub a fost eliminat. Cuburi ramase: " + objects.Count);
            }
        }
    }
}
