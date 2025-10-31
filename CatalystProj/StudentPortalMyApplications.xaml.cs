using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
    /// Interaction logic for StudentPortalMyApplications.xaml
    /// </summary>
    public partial class StudentPortalMyApplications : Page
    {
        string std_id;
        string selected_crs_code = "";
        string selected_crs_status = "";

        public StudentPortalMyApplications(string std_id)
        {
            this.std_id = std_id;
            InitializeComponent();
            populateGrid();
        }

        // Add columns dynamically
        private void modifyGridColumns(List<string> columnList)
        {
            ApplicationsGrid.Columns.Clear();

            for (int i = 0; i < columnList.Count; i++)
            {
                ApplicationsGrid.Columns.Add(new DataGridTextColumn
                {
                    Header = columnList[i],
                    Binding = new Binding($"[{i}]") // Bind to the index of the inner list
                });
            }
        }

        private void populateGrid()
        {
            ApplicationsGrid.Items.Clear();

            DatabaseGateway db = new DatabaseGateway();

            List<List<string>> result = db.executeQuery("SELECT crs_offered_code, crs_name, fac_name, grade, role, status FROM StudentApplicationsView WHERE std_id = @std_id;", new List<string> { "@std_id" }, new List<string> { std_id });


            modifyGridColumns(new List<string> { "Crs Code", "Crs Title", "Instructor", "Grade", "Position", "Status" });

            foreach (var row in result)
            {
                ApplicationsGrid.Items.Add(row);
            }

            if (result.Count < 1)
            {
                MessageBox.Show("You have not submitted any assistant request application.", "Error Data Fetching", MessageBoxButton.OK, MessageBoxImage.Warning);
                BtnSubmitRequest.IsEnabled = false;
                BtnSubmitRequest.Opacity = 0.2;
                ApplicationsGrid.Columns.Clear();
            }
            else
            {
                lblError.Content = "";
            }
        }

        private void BtnClickedApplyForRole(object sender, RoutedEventArgs e)
        {
            StudentPortalApplyForRole newPage = new StudentPortalApplyForRole(std_id);
            MainFrame.Navigate(newPage);

        }

        private void BtnClickedHome(object sender, RoutedEventArgs e)
        {

            StudentPortalHome newWindow = new StudentPortalHome(std_id);
            newWindow.Show();
            Window.GetWindow(this).Close();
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

        private void BtnClickedCancelRequest(object sender, RoutedEventArgs e)
        {
            if (selected_crs_code == "" || selected_crs_status == "")
            {
                MessageBox.Show("You have not selected any course.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else if (selected_crs_status == "Approved")
            {
                MessageBox.Show("You cannot delete an approved request.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                MessageBoxResult output = MessageBox.Show("Are you sure to delete the submitted application.", "Confirmation Needed", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (output == MessageBoxResult.Yes)
                {
                    DatabaseGateway db = new DatabaseGateway();

                    db.executeNonQuery("DELETE FROM AssitantRequests WHERE std_id = @std_id and crs_offered_code = @crs_id;", new List<string> { "@std_id", "@crs_id" }, new List<string> { std_id, selected_crs_code });

                    MessageBox.Show("Request deleted sucessfully.", "Action Success", MessageBoxButton.OK, MessageBoxImage.Information);

                    populateGrid();
                }
            }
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

        private void ApplicationsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DataGrid dataGrid = sender as DataGrid;
            if (dataGrid != null && dataGrid.SelectedItem != null)
            {
                // Retrieve selected row's data
                var selectedRow = (dynamic)dataGrid.SelectedItem;

                // Set the value of the text fields
                selected_crs_code = selectedRow[0];

                selected_crs_status = selectedRow[5];
            }
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {

        }

        private void BtnClickedViewMarks(object sender, RoutedEventArgs e)
        {
            StudentPortalViewMarks newPage = new StudentPortalViewMarks(std_id);
            MainFrame.Navigate(newPage);
        }
    }
}
