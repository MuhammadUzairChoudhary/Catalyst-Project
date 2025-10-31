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
    /// Interaction logic for TeacherPortalSemesterControl.xaml
    /// </summary>
    public partial class TeacherPortalSemesterControl : Page
    {
        string fac_id = "";
        string selected_crs_id = "";
        string type = "";

        public TeacherPortalSemesterControl(string fac_id)
        {
            InitializeComponent();
            this.fac_id = fac_id;

            BtnEndSemester.Opacity = 0.2;
            BtnEndSemester.IsEnabled = false;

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

            if (result.Count <= 0)
            {
                lblErr.Background = Brushes.Yellow;
            }
            else
            {
                lblErr.Content = "";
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

        private void BtnClickedApplications(object sender, RoutedEventArgs e)
        {
            TeacherPortalReceivedApplications newPage = new TeacherPortalReceivedApplications(fac_id);
            MainFrame.Navigate(newPage);
        }

        private void BtnClickedEndSemester(object sender, RoutedEventArgs e)
        {
            if (selected_crs_id == "")
            {
                MessageBox.Show("You have not selected any course.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            MessageBoxResult output = MessageBox.Show("Are you sure to end the semester for this course.", "Confirmation Needed", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (output == MessageBoxResult.Yes)
            {
                DatabaseGateway db = new DatabaseGateway();

                if (type == "Theory")
                {
                    List<List<string>> result = db.executeQuery("SELECT COUNT(*) FROM CourseEnrollment WHERE crs_offered_code = @crs_id;", new List<string> { "@crs_id" }, new List<string> { selected_crs_id });

                    int numStd = int.Parse(result[0][0]);

                    result = db.executeQuery("SELECT std_id FROM Assistant WHERE crs_offering_code = @crs_id;", new List<string> { "@crs_id" }, new List<string> { selected_crs_id });

                    foreach (var row in result)
                    {
                        db.executeQuery("INSERT INTO Payment (crs_offering_code, std_id, ammount, is_approved, is_released) VALUES (@crs_id, @std_id, @ammount, @is_approved, @is_released);", new List<string> { "@crs_id", "@std_id", "@ammount", "@is_approved", "@is_released" }, new List<string> { selected_crs_id, row[0], (numStd * 250).ToString(), "0", "0" });
                    }
                }
                else
                {
                    List<List<string>> result = db.executeQuery("SELECT std_id, COUNT(*) AS attendance_count FROM LDAttendance WHERE crs_offered_code = @crs_id AND status IN ('P', 'L') GROUP BY std_id;", new List<string> { "@crs_id" }, new List<string> { selected_crs_id });

                    foreach (var row in result)
                    {
                        db.executeQuery("INSERT INTO Payment (crs_offering_code, std_id, ammount, is_approved, is_released) VALUES (@crs_id, @std_id, @ammount, @is_approved, @is_released);", new List<string> { "@crs_id", "@std_id", "@ammount", "@is_approved", "@is_released" }, new List<string> { selected_crs_id, row[0], (int.Parse(row[1]) * 1500).ToString(), "0", "0" });
                    }
                }

                MessageBox.Show("Course Finalized Sucessfully.", "Error", MessageBoxButton.OK, MessageBoxImage.Information);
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

                BtnEndSemester.Opacity = 1;
                BtnEndSemester.IsEnabled = true;
            }
        }
    }
}

