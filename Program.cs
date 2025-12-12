using Meteoro;
using System;
using System.Windows.Forms;

namespace Meteoro // ?? cambia esto al namespace real de tu proyecto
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

            // ?? aquí se instancia tu formulario principal
            Application.Run(new FormMeteoro());
        }
    }
}
