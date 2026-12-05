using LMS_Gui;

namespace LMS
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new page());
            // new LMS.UI.ConsoleTest().Run();
        }
    }
}