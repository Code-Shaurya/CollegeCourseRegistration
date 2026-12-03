using System;
using System.Windows.Forms;
using CollegeCourseRegistration.Services;

namespace CollegeCourseRegistration
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);

            IRegistrationService registrationService = new RegistrationManager();
            Application.Run(new MainForm(registrationService));
        }
    }
}
