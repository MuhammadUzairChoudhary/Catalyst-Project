using CatalystProj;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Converters;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CatalystProj
{
    /// <summary>
    /// Interaction logic for AdminPortalReceivedApplications.xaml
    /// </summary>
    public partial class AdminPortalReceivedApplications : Page
    {
        string admin_id = "";
        string selected_std_id = "";
        string selected_crs_id = "";
        string selected_crs_status = "";

        public AdminPortalReceivedApplications(string admin_id)
        {
            InitializeComponent();
            this.admin_id = admin_id;
            populateGrid();

            BtnDeclineRequest.Opacity= 0.2;
            BtnDeclineRequest.IsEnabled = false;

            BtnAcceptRequest.Opacity = 0.2;
            BtnAcceptRequest.IsEnabled = false;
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

            MessageBox.Show(admin_id);

            List<List<string>> result = db.executeQuery("SELECT crs_offered_code, crs_name, fac_name, std_id, std_name, role_key, grade, cgpa, status FROM StudentApplicationsView;", new List<string> { "@fac_id" }, new List<string> { admin_id });

            modifyGridColumns();

            foreach (var row in result)
            {
                ApplicationsGrid.Items.Add(row);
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

        private void BtnClickedPayments(object sender, RoutedEventArgs e)
        {
            AdminPortalPayments newPage = new AdminPortalPayments(admin_id);
            MainFrame.Navigate(newPage);
        }

        private void BtnClickedHome(object sender, RoutedEventArgs e)
        {
            AdminPortalHome newWindow = new AdminPortalHome(admin_id);
            newWindow.Show();
            Window.GetWindow(this).Close();
        }

        private void BtnClickedSearchByCourseCode(object sender, RoutedEventArgs e)
        {

        }

        private void BtnClickedSearchByTeacherName(object sender, RoutedEventArgs e)
        {

        }

        private void BtnClickedAcceptRequest(object sender, RoutedEventArgs e)
        {
            if (selected_crs_id == "" || selected_std_id == "")
            {
                MessageBox.Show("You have not selected any record.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBoxResult output = MessageBox.Show("Are you sure to approve the application.", "Confirmation Needed", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (output == MessageBoxResult.Yes)
            {
                DatabaseGateway db = new DatabaseGateway();

                db.executeNonQuery("UPDATE AssitantRequests SET status = @status WHERE std_id = @std_id and crs_offered_code = @crs_id;", new List<string> { "@status", "@std_id", "@crs_id" }, new List<string> { "Approved", selected_std_id, selected_crs_id });
  
                db.executeNonQuery("INSERT INTO Assistant VALUES (@crs_id, @std_id);", new List<string> { "@crs_id", "@std_id"}, new List<string> {selected_crs_id, selected_std_id });
                // Send an Email Here
                MessageBox.Show("Request accepted sucessfully.", "Action Success", MessageBoxButton.OK, MessageBoxImage.Information);

                populateGrid();
            }
        }

        private void BtnClickedDeclineRequest(object sender, RoutedEventArgs e)
        {
            if (selected_crs_id == "" || selected_std_id == "")
            {
                MessageBox.Show("You have not selected any record.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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

        private void ApplicationsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DataGrid dataGrid = sender as DataGrid;
            if (dataGrid != null && dataGrid.SelectedItem != null)
            {
                // Retrieve selected row's data
                var selectedRow = (dynamic)dataGrid.SelectedItem;

                // Set the value of the text fields
                selected_crs_id = selectedRow[0];
                selected_std_id = selectedRow[3];
                selected_crs_status = selectedRow[8];

                MessageBox.Show(selected_crs_id);
                if (selected_crs_status == "Pending-by-Admin")
                {
                    BtnDeclineRequest.Opacity = 1;
                    BtnDeclineRequest.IsEnabled = true;

                    BtnAcceptRequest.Opacity = 1;
                    BtnAcceptRequest.IsEnabled = true;
                }
            }
        }
    }
}
