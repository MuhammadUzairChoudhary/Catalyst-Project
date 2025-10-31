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
    /// Interaction logic for TeacherPortalReceivedApplications.xaml
    /// </summary>
    public partial class TeacherPortalReceivedApplications : Page
    {
        string fac_id;
        string selected_std_id = "";
        string selected_crs_id = "";
        string selected_crs_status = "";
        public TeacherPortalReceivedApplications(string fac_id)
        {
            InitializeComponent();
            this.fac_id = fac_id;

            BtnDeclineRequest.Opacity = 0.2;
            BtnDeclineRequest.IsEnabled = false;

            BtnAcceptRequest.Opacity = 0.2;
            BtnAcceptRequest.IsEnabled = false;

            populateGrid();
        }

        private void modifyGridColumns()
        {
            int i = 0;
            foreach (var column in ApplicationsGrid.Columns)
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
            ApplicationsGrid.Items.Clear();

            DatabaseGateway db = new DatabaseGateway();

            MessageBox.Show(fac_id);

            List<List<string>> result = db.executeQuery("SELECT S.std_id, S.std_name, crs_offered_code, crs_name, grade, S.cgpa, role_key, status FROM StudentApplicationsView SA JOIN Students S ON SA.std_id = S.std_id WHERE fac_id = @fac_id;", new List<string> { "@fac_id" }, new List<string> { fac_id });

            modifyGridColumns();

            foreach (var row in result)
            {
                ApplicationsGrid.Items.Add(row);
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

        private void BtnClickedAcceptRequest(object sender, RoutedEventArgs e)
        {
            if (selected_crs_id == "" || selected_std_id == "")
            {
                MessageBox.Show("You have not selected any record.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                MessageBoxResult output = MessageBox.Show("Are you sure to approve the application.", "Confirmation Needed", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (output == MessageBoxResult.Yes)
                {
                    DatabaseGateway db = new DatabaseGateway();

                    db.executeNonQuery("UPDATE AssitantRequests SET status = @status WHERE std_id = @std_id and crs_offered_code = @crs_id;", new List<string> { "@status", "@std_id", "@crs_id" }, new List<string> { "Pending-by-Admin", selected_std_id, selected_crs_id });

                    MessageBox.Show("Request accepted sucessfully.", "Action Success", MessageBoxButton.OK, MessageBoxImage.Information);

                    populateGrid();
                }
            }
        }

        private void BtnClickedDeclineRequest(object sender, RoutedEventArgs e)
        {
            if (selected_crs_id == "" || selected_std_id == "")
            {
                MessageBox.Show("You have not selected any record.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else if (selected_crs_status == "Approved")
            {
                MessageBox.Show("You cannot decline an approved request.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                MessageBoxResult output = MessageBox.Show("Are you sure to decline the application.", "Confirmation Needed", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (output == MessageBoxResult.Yes)
                {
                    DatabaseGateway db = new DatabaseGateway();

                    db.executeNonQuery("UPDATE AssitantRequests SET status = @status WHERE std_id = @std_id and crs_offered_code = @crs_id;", new List<string> { "@status", "@std_id", "@crs_id" }, new List<string> { "Denied", selected_std_id, selected_crs_id });

                    MessageBox.Show("Request denied sucessfully.", "Action Success", MessageBoxButton.OK, MessageBoxImage.Information);

                    populateGrid();
                }
            }
        }

        private void BtnClickedHome(object sender, RoutedEventArgs e)
        {
            TeacherPortalHome newWindow = new TeacherPortalHome(fac_id);
            newWindow.Show();
            Window.GetWindow(this).Close();
        }

        private void BtnClickedCourses(object sender, RoutedEventArgs e)
        {
            TeacherPortalCourses newPage = new TeacherPortalCourses(fac_id);
            MainFrame.Navigate(newPage);
        }

        private void ApplicationsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DataGrid dataGrid = sender as DataGrid;
            if (dataGrid != null && dataGrid.SelectedItem != null)
            {
                // Retrieve selected row's data
                var selectedRow = (dynamic)dataGrid.SelectedItem;

                // Set the value of the text fields
                selected_std_id = selectedRow[0];
                selected_crs_id = selectedRow[2];
                selected_crs_status = selectedRow[7];

                BtnDeclineRequest.Opacity = 1;
                BtnDeclineRequest.IsEnabled = true;

                BtnAcceptRequest.Opacity = 1;
                BtnAcceptRequest.IsEnabled = true;
            }
        }
    }
}
