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
    /// Interaction logic for TeacherPortalCourses.xaml
    /// </summary>
    public partial class TeacherPortalCourses : Page
    {
        string fac_id = "";
        string selected_crs_id = "";
        string type = "";

        public TeacherPortalCourses(string fac_id)
        {
            InitializeComponent();
            this.fac_id = fac_id;

            BtnEvaluations.Opacity = 0.2;
            BtnEvaluations.IsEnabled = false;

            BtnMarkAttendance.Opacity = 0.2;
            BtnMarkAttendance.IsEnabled = false;

            populateGrid();
        }

        private void modifyGridColumns()
        {
            int i = 0;
            foreach (var column in CoursesGrid.Columns)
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
            CoursesGrid.Items.Clear();

            DatabaseGateway db = new DatabaseGateway();

            List<List<string>> result = db.executeQuery("SELECT crs_code, crs_offered_code, crs_name, type, program_id FROM CourseView WHERE fac_id = @fac_id;", new List<string> { "@fac_id" }, new List<string> { fac_id });

            modifyGridColumns();

            foreach (var row in result)
            {
                CoursesGrid.Items.Add(row);
            }
        }

        private void BtnClickedMarkAttendance(object sender, RoutedEventArgs e)
        {
            TeacherPortalMarkAttendance newPage = new TeacherPortalMarkAttendance(fac_id, selected_crs_id);
            MainFrame.Navigate(newPage);
        }

        private void BtnClickedEvaluations(object sender, RoutedEventArgs e)
        {
            TeacherPortalEvaluations newPage = new TeacherPortalEvaluations(fac_id, selected_crs_id);
            MainFrame.Navigate(newPage);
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

        private void CoursesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DataGrid dataGrid = sender as DataGrid;
            if (dataGrid != null && dataGrid.SelectedItem != null)
            {
                // Retrieve selected row's data
                var selectedRow = (dynamic)dataGrid.SelectedItem;

                // Set the value of the text fields
                selected_crs_id = selectedRow[1];
                type = selectedRow[3];

                if (type == "Lab")
                {
                    BtnMarkAttendance.Opacity = 1;
                    BtnMarkAttendance.IsEnabled = true;
                }
                BtnEvaluations.Opacity = 1;
                BtnEvaluations.IsEnabled = true;
            }
        }
    }
}
