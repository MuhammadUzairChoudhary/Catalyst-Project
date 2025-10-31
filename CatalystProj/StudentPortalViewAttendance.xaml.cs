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
    /// Interaction logic for StudentPortalViewAttendance.xaml
    /// </summary>
    public partial class StudentPortalViewAttendance : Page
    {
        string std_id = "";
        string crs_id = "";

        public StudentPortalViewAttendance(string std_id, string crs_id)
        {
            this.std_id = std_id;
            InitializeComponent();
            this.crs_id = crs_id;

            DatabaseGateway db = new DatabaseGateway();

            List<List<string>> result = db.executeQuery("SELECT crs_name, credit_hrs FROM Course JOIN CourseOffered ON Course.crs_code = CourseOffered.crs_code WHERE CourseOffered.crs_offered_code = @crs_code;", new List<string> { "@crs_code" }, new List<string> { crs_id });

            lblCourseCode.Content = crs_id;
            lblCourseTitle.Content = result[0][0];
            lblCrHr.Content = result[0][1];

            result = db.executeQuery("SELECT std_name FROM Students WHERE std_id = @std_id;", new List<string> { "@std_id" }, new List<string> { std_id });
            lblAssitantName.Content = result[0][0];
            lblStdId.Content = std_id;

            result = db.executeQuery("SELECT ((CAST(SUM(CASE WHEN status IN ('P', 'L') THEN 1 ELSE 0 END) AS INT) / NULLIF(COUNT(*), 0)) * 100) AS attendance_percentage FROM LDAttendance WHERE std_id = @std_id AND crs_offered_code = @crs_offered_code;", new List<string> { "@std_id", "@crs_offered_code" }, new List<string> { std_id, crs_id });

            if (result[0][0] == "")
            {
                lblPercentage.Content = "-";
            }
            else
            {
                lblPercentage.Content = result[0][0];
            }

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

            List<List<string>> result = db.executeQuery("SELECT CONVERT(varchar, attendance_date, 105), status FROM LDAttendance WHERE crs_offered_code = @crs_id AND std_id = @std_id ORDER BY attendance_date;", new List<string> { "@crs_id", "@std_id" }, new List<string> { crs_id , std_id });

            modifyGridColumns();

            List<List<string>> results = new List<List<string>>();

            for (int i = 0; i < result.Count; i++)
            {
                results.Add(new List<string>{ (i+1).ToString(), result[i][0], "1", result[i][1] });
            }

            foreach (var row in results)
            {
                AttendanceGrid.Items.Add(row);
            }

            if (results.Count <= 0)
            {
                lblErr.Background = Brushes.Yellow;
            }
            else
            {
                lblErr.Content = "Attendance Details";
            }

        }

        private void BtnClickedCurrentRoles(object sender, RoutedEventArgs e)
        {
            StudentPortalCurrentRoles newPage = new StudentPortalCurrentRoles(std_id);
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

        private void BtnClickedApplyForRole(object sender, RoutedEventArgs e)
        {
            StudentPortalApplyForRole newPage = new StudentPortalApplyForRole(std_id);
            MainFrame.Navigate(newPage);
        }

        private void BtnClickedPayments(object sender, RoutedEventArgs e)
        {
            StudentPortalPayments newPage = new StudentPortalPayments(std_id);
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

        private void BtnClickedViewMarks(object sender, RoutedEventArgs e)
        {
            StudentPortalViewMarks newPage = new StudentPortalViewMarks(std_id);
            MainFrame.Navigate(newPage);
        }

    }
}
