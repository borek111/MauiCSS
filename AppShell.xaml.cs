namespace LosowanieDoOdpowiedzi
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Views.ClassManagementPage), typeof(Views.ClassManagementPage));
            Routing.RegisterRoute(nameof(Views.StudentListPage), typeof(Views.StudentListPage));
            Routing.RegisterRoute(nameof(Views.AttendancePage), typeof(Views.AttendancePage));
        }
    }
}
