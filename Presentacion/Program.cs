using System;
using System.Windows.Forms;
using Presentacion; // <--- ¡Esta línea resuelve el error 'Form1' si el namespace es 'Presentacion'!

namespace Presentacion
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new Form1());
        }
    }
}