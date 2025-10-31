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
    /// Interaction logic for StudentPortalPayments.xaml
    /// </summary>
    public partial class StudentPortalPayments : Page
    {
        string std_id;

        public StudentPortalPayments(string std_id)
        {
            this.std_id = std_id;
            InitializeComponent();

            DatabaseGateway db = new DatabaseGateway();

            List<List<string>> result = db.executeQuery("SELECT std_name, cgpa FROM Students WHERE std_id = @std_id;", new List<string> { "@std_id" }, new List<string> { std_id });

            lblAssitantName.Content = result[0][0];
            lblCGPA.Content = result[0][1];
            lblStdId.Content = std_id;

            result = db.executeQuery("SELECT COUNT(*) FROM(SELECT c.crs_code FROM Course c WHERE c.is_crs = 1 AND EXISTS(SELECT 1 FROM CourseOffered co JOIN Assistant a ON a.crs_offered_code = co.crs_offered_code WHERE co.crs_code = c.crs_code AND a.std_id = @std_id)) AS TACount;", new List<string> { "@std_id" }, new List<string> { std_id });

            lblTACount.Content = result[0][0] + " Courses";

            result = db.executeQuery("SELECT COUNT(*) FROM(SELECT c.crs_code FROM Course c WHERE c.is_crs = 0 AND EXISTS(SELECT 1 FROM CourseOffered co JOIN Assistant a ON a.crs_offered_code = co.crs_offered_code WHERE co.crs_code = c.crs_code AND a.std_id = @std_id)) AS TACount;", new List<string> { "@std_id" }, new List<string> { std_id });

            lblLDCount.Content = result[0][0] + " Labs";

            populateGrid();
        }

        // Add columns dynamically
        private void modifyGridColumns()
        {
            int i = 0;
            foreach (var column in PaymentsGrid.Columns)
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
            PaymentsGrid.Items.Clear();

            DatabaseGateway db = new DatabaseGateway();

            List<List<string>> results = db.executeQuery("SELECT crs_offered_code, crs_name, role_key, ammount, is_approved, is_released FROM Payment P JOIN CourseOffered CO ON CO.crs_offered_code = P.crs_offering_code JOIN Course C ON C.crs_code = CO.crs_code JOIN CourseLookup CL ON CL.is_crs = C.is_crs WHERE P.std_id = @std_id;", new List<string> { "@std_id" }, new List<string> { std_id });

            modifyGridColumns();

            for (int i= 0; i < results.Count; i++)
            {
                List<string> row = new List<string>();
                row.Add(results[i][0]);
                row.Add(results[i][1]);
                row.Add(results[i][2]);

                List<List<string>> result = db.executeQuery("SELECT COUNT(*) FROM CourseEnrollment WHERE crs_offered_code = @crs_id;", new List<string> { "@crs_id" }, new List<string> { results[i][0] });

                row.Add(result[0][0]);

                if (results[i][2] == "TA")
                {
                    result = db.executeQuery("SELECT COUNT(DISTINCT assesment_name) FROM Marks WHERE crs_offering_code = @crs_id;", new List<string> { "@crs_id" }, new List<string> { results[i][0] });
                }
                else
                {
                    result = db.executeQuery("SELECT count(*) FROM LDAttendance WHERE std_id = @std_id AND crs_offered_code = @crs_id AND status IN ('P', 'L');", new List<string> { "@std_id", "@crs_id" }, new List<string> { std_id, results[i][0] });
                }
                row.Add(result[0][0]);
                row.Add(results[i][3]);

                if (results[i][5] == "True")
                {
                    row.Add("Released");
                }
                else if (results[i][4] == "True")
                {
                    row.Add("Approved");
                }
                else
                {
                    row.Add("Pending");
                }

                PaymentsGrid.Items.Add(row);
            }
            if (results.Count <= 0)
            {
                lblErr.Background = Brushes.Yellow;
            }
            else
            {
                lblErr.Content = "";
            }
        }
        private void BtnClickedPrintReceipt(object sender, RoutedEventArgs e)
        {

        }

        private void BtnClickedHome(object sender, RoutedEventArgs e)
        {
            StudentPortalHome newWindow = new StudentPortalHome(std_id);
            newWindow.Show();
            Window.GetWindow(this).Close();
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

        private void BtnClickedApplyForRole(object sender, RoutedEventArgs e)
        {
            StudentPortalApplyForRole newPage = new StudentPortalApplyForRole(std_id);
            MainFrame.Navigate(newPage);
        }

        private void BtnClickedLogOut(object sender, RoutedEventArgs e)
        {
            MessageBoxResult output = MessageBox.Show("Are you sure to log out.", "Confirmation Needed", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (output == MessageBoxResult.Yes)
            {
                StudentPortalHome newWindow = new StudentPortalHome(std_id);
                newWindow.Show();
                Window.GetWindow(this).Close();
            }
        }

        private void BtnClickedViewMarks(object sender, RoutedEventArgs e)
        {
            StudentPortalViewMarks newPage = new StudentPortalViewMarks(std_id);
            MainFrame.Navigate(newPage);
        }
    }
}
