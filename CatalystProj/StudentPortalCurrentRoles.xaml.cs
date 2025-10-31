using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Navigation;

namespace CatalystProj
{
    /// <summary>
    /// Interaction logic for StudentPortalCurrentApplications.xaml
    /// </summary>
    public partial class StudentPortalCurrentRoles : Page
    {
        string std_id;
        string crs_code;

        public StudentPortalCurrentRoles(string std_id)
        {
            this.std_id = std_id;
            InitializeComponent();
            populateGrid();

            BtnProceed.Opacity = 0.2;
            BtnProceed.IsEnabled = false;

            BtnViewAttendance.Opacity = 0.2;
            BtnViewAttendance.IsEnabled = false;
        }

        // Add columns dynamically
        private void modifyGridColumns(List<string> columnList)
        {
            CurrentRolesGrid.Columns.Clear();

            for (int i = 0; i < columnList.Count; i++)
            {
                CurrentRolesGrid.Columns.Add(new DataGridTextColumn
                {
                    Header = columnList[i],
                    Binding = new Binding($"[{i}]") // Bind to the index of the inner list
                });
            }
        }

        private void populateGrid()
        {
            CurrentRolesGrid.Items.Clear();

            DatabaseGateway db = new DatabaseGateway();

            List<List<string>> result = db.executeQuery("SELECT crs_offered_code, crs_name, fac_name, program_id, std_count, assesment_count, role FROM CourseOfferedView WHERE std_id = @std_id;", new List<string> { "@std_id" }, new List<string> { std_id });


            modifyGridColumns(new List<string> { "Crs Code", "Crs Title", "Instructor", "Program", "No of Students", "No of Evaluations", "Position" });

            foreach (var row in result)
            {
                CurrentRolesGrid.Items.Add(row);
            }

            if (result.Count < 1)
            {
                MessageBox.Show("You do not have any current assistant role.", "Error Data Fetching", MessageBoxButton.OK, MessageBoxImage.Warning);
                BtnViewAttendance.IsEnabled = false;
                BtnViewAttendance.Opacity = 0.2;

                BtnProceed.IsEnabled = false;
                BtnProceed.Opacity = 0.2;

                CurrentRolesGrid.Columns.Clear();
            }
            else
            {
                lblError.Content = "";
            }
        }

        private void CurrentRolesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DataGrid dataGrid = sender as DataGrid;
            if (dataGrid != null && dataGrid.SelectedItem != null)
            {
                // Retrieve selected row's data
                var selectedRow = (dynamic)dataGrid.SelectedItem;

                // Set the value of the text fields
                crs_code = selectedRow[0];

                BtnProceed.IsEnabled = true;
                BtnProceed.Opacity = 1;

                DatabaseGateway db = new DatabaseGateway();

                List<List<string>> result = db.executeQuery("SELECT is_crs FROM CourseOffered JOIN Course ON CourseOffered.crs_code = Course.crs_code WHERE crs_offered_code = @crs_code;", new List<string> { "@crs_code" }, new List<string> { crs_code });

                if (result[0][0] != "True")
                {
                    BtnViewAttendance.IsEnabled = true;
                    BtnViewAttendance.Opacity = 1;
                }
                else
                {
                    BtnViewAttendance.IsEnabled = false;
                    BtnViewAttendance.Opacity = 0.2;
                }
            }
        }

        private void BtnClickedPayments(object sender, RoutedEventArgs e)
        {
            StudentPortalPayments newPage = new StudentPortalPayments(std_id);
            MainFrame.Navigate(newPage);
        }

        private void BtnClickedApplyForRole(object sender, RoutedEventArgs e)
        {
            StudentPortalApplyForRole newPage = new StudentPortalApplyForRole(std_id);
            MainFrame.Navigate(newPage);
        }

        private void BtnClickedMyApplications(object sender, RoutedEventArgs e)
        {
            StudentPortalMyApplications newPage = new StudentPortalMyApplications(std_id);
            MainFrame.Navigate(newPage);
        }

        private void BtnClickedHome(object sender, RoutedEventArgs e)
        {
            StudentPortalHome newWindow = new StudentPortalHome(std_id);
            newWindow.Show();
            Window.GetWindow(this).Close();
        }

        private void BtnClickedSubmitRequest(object sender, RoutedEventArgs e)
        {

        }

        private void BtnClickedLogOut(object sender, RoutedEventArgs e)
        {
            MessageBoxResult output = MessageBox.Show("Are you sure to log out?", "Confirmation Needed", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (output == MessageBoxResult.Yes)
            {
                Login newWindow = new Login();
                newWindow.Show();
                Window.GetWindow(this).Close();
            }
        }

        private void BtnClickedViewMarks(object sender, RoutedEventArgs e)
        {
            StudentPortalCourses newPage = new StudentPortalCourses(std_id);
            MainFrame.Navigate(newPage);
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {

        }

        private void BtnClickedNewEvaluation(object sender, RoutedEventArgs e)
        {
            StudentPortalAddEvaluation newPage = new StudentPortalAddEvaluation(std_id, crs_code);
            MainFrame.Navigate(newPage);
        }

        private void BtnClickedViewAttendance(object sender, RoutedEventArgs e)
        {
            StudentPortalViewAttendance newPage = new StudentPortalViewAttendance(std_id, crs_code);
            MainFrame.Navigate(newPage);
        }
    }
}
