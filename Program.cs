using System;

namespace ConsoleApp
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            using (var win = new Window3D())
            {
                win.Run(60.0);
            }
        }
    }
}
