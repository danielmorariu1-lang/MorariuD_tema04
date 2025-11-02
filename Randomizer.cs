using OpenTK;
using System;
using System.Drawing;

namespace ConsoleApp
{
    class Randomizer
    {
        private readonly Random r;

        private const int LOW_COORD_VAL = -25;
        private const int HIGH_COORD_VAL = 25;

        private const int COLOR_MIN = 0;
        private const int COLOR_MAX_EXCLUSIVE = 256;

        private const int LOW_INT_VAL = -25;
        private const int HIGH_INT_VAL = 26;

        // Inițializează generatorul de numere aleatoare
        public Randomizer()
        {
            r = new Random();
        }

        // Generează o culoare RGB aleatoare
        public Color RandomColor()
        {
            int genR = r.Next(COLOR_MIN, COLOR_MAX_EXCLUSIVE);
            int genG = r.Next(COLOR_MIN, COLOR_MAX_EXCLUSIVE);
            int genB = r.Next(COLOR_MIN, COLOR_MAX_EXCLUSIVE);
            return Color.FromArgb(genR, genG, genB);
        }

        // Generează un punct 3D cu coordonate aleatoare în intervalul standard
        public Vector3 Random3DPoint()
        {
            int genA = r.Next(LOW_COORD_VAL, HIGH_COORD_VAL + 1);
            int genB = r.Next(LOW_COORD_VAL, HIGH_COORD_VAL + 1);
            int genC = r.Next(LOW_COORD_VAL, HIGH_COORD_VAL + 1);
            return new Vector3(genA, genB, genC);
        }

        // Generează un întreg aleator în intervalul standard
        public int RandomInt() => r.Next(LOW_INT_VAL, HIGH_INT_VAL);

        // Generează un întreg aleator într-un interval specificat
        public int RandomInt(int minVal, int maxVal) => r.Next(minVal, maxVal);

        // Generează un întreg aleator între 0 și maxVal
        public int RandomInt(int maxVal) => r.Next(maxVal);
    }
}
