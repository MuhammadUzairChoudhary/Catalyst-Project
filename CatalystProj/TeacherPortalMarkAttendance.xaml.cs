using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CatalystProj
{
    /// <summary>
    /// Interaction logic for TeacherPortalMarkAttendance.xaml
    /// </summary>
    public partial class TeacherPortalMarkAttendance : Page
    {
        string fac_id = "";
        string crs_id = "";
        public TeacherPortalMarkAttendance(string fac_id, string crs_id)
        {
            InitializeComponent();
            this.fac_id = fac_id;
            this.crs_id = crs_id;

            BtnAttendance.IsEnabled = false;
            BtnAttendance.Opacity= 0.2;
            populateGrid();
        }

        private void modifyGridColumns()
        {
            int i = 0;
            foreach (var column in AttendanceGrid.Columns)
            {
                if (column is DataGridBoundColumn boundColumn)
                {
                    boundColumn.Binding = new Binding($"[{i}]");
                    i++;
                }
            }
        }

        private void populateGrid()
        {
            AttendanceGrid.Items.Clear();

            DatabaseGateway db = new DatabaseGateway();

            List<List<string>> result = db.executeQuery("SELECT S.std_id, std_name, attendance_date, status FROM LDAttendance LA JOIN Students S ON LA.std_id = S.std_id WHERE crs_offered_code = @crs_id;", new List<string> { "@crs_id" }, new List<string> { crs_id });

            modifyGridColumns();

            foreach (var row in result)
            {
                AttendanceGrid.Items.Add(row);
            }
        }

        private void BtnClickedHome(object sender, RoutedEventArgs e)
        {
            TeacherPortalHome newWindow = new TeacherPortalHome(fac_id);
            newWindow.Show();
            Window.GetWindow(this).Close();
        }

        private void BtnClickedApplications(object sender, RoutedEventArgs e)
        {
            TeacherPortalReceivedApplications newPage = new TeacherPortalReceivedApplications(fac_id);
            MainFrame.Navigate(newPage);
        }

        private void BtnClickedCourses(object sender, RoutedEventArgs e)
        {
            TeacherPortalCourses newPage = new TeacherPortalCourses(fac_id);
            MainFrame.Navigate(newPage);
        }

        private void BtnClickedSemesterControl(object sender, RoutedEventArgs e)
        {
            TeacherPortalSemesterControl newPage = new TeacherPortalSemesterControl(fac_id);
            MainFrame.Navigate(newPage);
        }

        private void BtnClickedLogOut(object sender, RoutedEventArgs e)
        {
            MessageBoxResult output = MessageBox.Show("Are you sure to log out.", "Confirmation Needed", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (output == MessageBoxResult.Yes)
            {
                Login newWindow = new Login();
                newWindow.Show();
                Window.GetWindow(this).Close();
            }
        }

        private void BtnClickedMark(object sender, RoutedEventArgs e)
        {

        }
    }
}
