using System;
using System.Windows.Forms;

namespace EstructuraDeDatos
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new UI.frmPrincipal());
        }
    }
}


