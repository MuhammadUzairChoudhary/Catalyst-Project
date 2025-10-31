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
    /// Interaction logic for StudentPortalViewMarks.xaml
    /// </summary>
    public partial class StudentPortalViewMarks : Page
    {
        string std_id = "";
        string selected_crs_code = "";

        public StudentPortalViewMarks(string std_id)
        {
            InitializeComponent();
            this.std_id = std_id;

            DatabaseGateway db = new DatabaseGateway();

            List<List<string>> result = db.executeQuery("SELECT std_name, cgpa FROM Students WHERE std_id = @std_id;", new List<string> { "@std_id" }, new List<string> { std_id });

            lblStdName.Content = result[0][0];
            lblStdId.Content = std_id;

            BtnSubmitRequest.Opacity = 0.2;
            BtnSubmitRequest.IsEnabled = false;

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

            List<List<string>> result = db.executeQuery("SELECT CO.crs_offered_code, C.crs_name, C.credit_hrs, CO.program_id, CL.type FROM CourseOffered CO JOIN Course C ON CO.crs_code = C.crs_code JOIN CourseEnrollment CE ON CE.crs_offered_code = CO.crs_offered_code JOIN CourseLookup CL ON CL.is_crs = C.is_crs WHERE CE.std_id = @std_id;", new List<string> { "@std_id" }, new List<string> { std_id });

            modifyGridColumns();

            foreach (var row in result)
            {
                CoursesGrid.Items.Add(row);
            }
            
            if (result.Count <= 0)
            {
                lblErr.Background = Brushes.Yellow;
            }
            else
            {
                lblErr.Content = "";
            }
        }

        private void BtnClickedHome(object sender, RoutedEventArgs e)
        {
            StudentPortalHome newWindow = new StudentPortalHome(std_id);
            newWindow.Show();
            Window.GetWindow(this).Close();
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

        private void BtnClickedCurrentRoles(object sender, RoutedEventArgs e)
        {
            StudentPortalCurrentRoles newPage = new StudentPortalCurrentRoles(std_id);
            MainFrame.Navigate(newPage);
        }

        private void BtnClickedPayments(object sender, RoutedEventArgs e)
        {
            StudentPortalPayments newPage = new StudentPortalPayments(std_id);
            MainFrame.Navigate(newPage);
        }

        private void BtnClickedViewMarks(object sender, RoutedEventArgs e)
        {
            StudentPortalCourses newPage = new StudentPortalCourses(std_id);
            MainFrame.Navigate(newPage);
        }



        private void BtnClickedLogOut(object sender, RoutedEventArgs e)
        {
            MessageBoxResult output = MessageBox.Show("Are you sure to log out.", "Confirmation Needed", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (output == MessageBoxResult.Yes)
            {
                var app = Application.Current.MainWindow;
                Login newWindow = new Login();
                newWindow.Show();
                app.Close();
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
                selected_crs_code = selectedRow[0];

                BtnSubmitRequest.Opacity = 1;
                BtnSubmitRequest.IsEnabled = true;
            }
        }

        private void BtnClickedViewCrsMarks(object sender, RoutedEventArgs e)
        {
            StudentPortalViewCourseMarks newPage = new StudentPortalViewCourseMarks(std_id, selected_crs_code);
            MainFrame.Navigate(newPage);
        }
    }
}
