using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionCourses
{
    internal static class Program
    {
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var connexion = new Connexion();

            if (connexion.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new Home());
            }
        }
    }
}