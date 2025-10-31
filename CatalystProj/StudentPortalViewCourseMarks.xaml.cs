using System;
using System.Collections;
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
using System.Windows.Shapes;

namespace CatalystProj
{
    /// <summary>
    /// Interaction logic for StudentPortalViewCourseMarks.xaml
    /// </summary>
    public partial class StudentPortalViewCourseMarks
    {
        string std_id = "";
        string crs_id = "";

        public StudentPortalViewCourseMarks(string std_id, string crs_id)
        {
            InitializeComponent();
            this.std_id = std_id;
            this.crs_id = crs_id;

            DatabaseGateway db = new DatabaseGateway();

            List<List<string>> result = db.executeQuery("SELECT std_name FROM Students WHERE std_id = @std_id;", new List<string> { "@std_id" }, new List<string> { std_id });

            lblStdName.Content = result[0][0];
            lblStdId.Content = std_id;

            result = db.executeQuery("SELECT crs_name, credit_hrs FROM Course C JOIN CourseOffered CO ON C.crs_code = CO.crs_code WHERE crs_offered_code = @crs_id;", new List<string> { "@crs_id" }, new List<string> { crs_id });

            lblCrsId.Content = crs_id;
            lblCrsName.Content = result[0][0];
            lblCrHr.Content = result[0][1];
        }

        private void modifyGridColumns()
        {
            int i = 0;
            foreach (var column in MarksGrid.Columns)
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
            MarksGrid.Items.Clear();

            DatabaseGateway db = new DatabaseGateway();

            List<List<string>> result = db.executeQuery("SELECT assesment_name, obtained_marks, total_marks, AVG(obtained_marks), MIN(obtained_marks), MAX(obtained_marks), is_approved FROM Marks GROUP BY std_id, crs_offering_code, assesment_name, obtained_marks, total_marks, is_approved HAVING crs_offering_code = @crs_id AND std_id = @std_id ORDER BY assesment_name;\r\n", new List<string> { "@crs_id", "@std_id" }, new List<string> { crs_id, std_id });

            modifyGridColumns();

            for (int i = 0; i < result.Count; i++)
            {
                result[i].Insert(0, (i + 1).ToString());

                if (result[i][6] == "True")
                {
                    result[i][6] = "Approved";
                }
                else
                {
                    result[i][6] = "Pending";
                }
                MarksGrid.Items.Add(result[i]);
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
            Application.Current.MainWindow.Close();
            StudentPortalHome newWindow = new StudentPortalHome(std_id);
            newWindow.Show();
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
                Application.Current.MainWindow.Close();
                Login newWindow = new Login();
                newWindow.Show();
            }
        }

        private void CoursesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        private void BtnClickedViewCrsMarks(object sender, RoutedEventArgs e)
        {
        }
    }
}
