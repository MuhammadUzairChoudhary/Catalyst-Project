using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace CatalystProj
{
    /// <summary>
    /// Interaction logic for StudentPortalApplyForRole.xaml
    /// </summary>
    public partial class StudentPortalApplyForRole : Page
    {
        string std_id;

        public StudentPortalApplyForRole(string std_id)
        {
            this.std_id = std_id;

            InitializeComponent();

            populateGrid();
        }

        // Add columns dynamically
        private void modifyGridColumns(List<string> columnList)
        {
            RolesGrid.Columns.Clear();

            for (int i = 0; i < columnList.Count; i++)
            {
                RolesGrid.Columns.Add(new DataGridTextColumn
                {
                    Header = columnList[i],
                    Binding = new Binding($"[{i}]") // Bind to the index of the inner list
                });
            }
        }

        private void populateGrid()
        {
            RolesGrid.Items.Clear();

            DatabaseGateway db = new DatabaseGateway();

            List<List<string>> result = db.executeQuery("SELECT * FROM ApplyForRoleView ORDER BY credit_hrs DESC, crs_name;", new List<string>(), new List<string>());


            modifyGridColumns(new List<string> { "Crs Code", "Crs Title", "Instructor", "Cr Hrs", "Program", "Position" });

            foreach (var row in result)
            {
                RolesGrid.Items.Add(row);
            }

        }

        private void BtnClickedPayments(object sender, RoutedEventArgs e)
        {
            StudentPortalPayments newPage = new StudentPortalPayments(std_id);
            MainFrame.Navigate(newPage);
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

        private void BtnClickedSubmitRequest(object sender, RoutedEventArgs e)
        {
            DatabaseGateway db = new DatabaseGateway();

            List<List<string>> result = db.executeQuery("SELECT cgpa FROM Students WHERE std_id = @std_id;", new List<string> { "@std_id" }, new List<string> { std_id });

            textBoxCGPA.Text = result[0][0];

            if (textBoxCrsCode.Text == "")
            {
                MessageBox.Show("You have not selected any course.", "Error Occured", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (db.executeQuery("SELECT crs_offered_code FROM CourseOffered WHERE crs_offered_code = @crs_offered_code;", new List<string> { "@crs_offered_code" }, new List<string> { textBoxCrsCode.Text }).Count < 1)
            {
                MessageBox.Show("An error has occured. The selected course code is invalid.", "Error Occured", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }


            if (db.executeQuery("SELECT std_id FROM AssitantRequests ar JOIN CourseOffered co ON co.crs_offered_code = ar.crs_offered_code  WHERE std_id = @std_id AND co.crs_offered_code = @crs_id;", new List<string> { "@std_id", "@crs_id" }, new List<string> { std_id, textBoxCrsCode.Text }).Count >= 1)
            {
                MessageBox.Show("You have already submitted Assitant Request for this course.", "Request Submission Cancelled", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (float.TryParse(result[0][0], out float number))
            {
                if (number < 2.7)
                {
                    MessageBox.Show("The minimum CGPA requirement to apply for assistant is 2.70.", "Request Submission Cancelled", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    result = db.executeQuery("SELECT grade FROM Students JOIN CoursePassed ON Students.std_id = CoursePassed.std_id JOIN CourseOffered ON CourseOffered.crs_code = CoursePassed.crs_code WHERE Students.std_id = @std_id AND CourseOffered.crs_offered_code = @crs_offered_code;", new List<string> { "@std_id", "@crs_offered_code" }, new List<string> { std_id, textBoxCrsCode.Text });

                    if (result.Count > 0)
                    {
                        textBoxGrade.Text = result[0][0];

                        if (result[0][0] == "A+" || result[0][0] == "A" || result[0][0] == "A-" || result[0][0] == "B+")
                        {
                            MessageBoxResult output = MessageBox.Show("Are you sure to Apply for Assistant.", "Confirmation Needed", MessageBoxButton.YesNo, MessageBoxImage.Question);

                            if (output == MessageBoxResult.Yes)
                            {
                                db.executeQuery("INSERT INTO AssitantRequests VALUES (@crs_code, @std_id, @status);", new List<string> { "@crs_code", "@std_id", "@status" }, new List<string> { textBoxCrsCode.Text, std_id, "Pending-by-Instructor" });

                                MessageBox.Show("Your request for Assistant has been submitted.", "Request Submitted", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                        }
                        else
                        {
                            MessageBox.Show("The minimum grade requirement to apply for assistant is B+.", "Request Submission Cancelled", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                    else
                    {
                        MessageBox.Show("You cannot apply for Assistant. You must have Passed the selected course before applying for assistant.", "Request Submission Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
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

        private void RolesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DataGrid dataGrid = sender as DataGrid;
            if (dataGrid != null && dataGrid.SelectedItem != null)
            {
                // Retrieve selected row's data
                var selectedRow = (dynamic)dataGrid.SelectedItem;

                // Set the value of the text fields
                textBoxCrsCode.Text = selectedRow[0];
                textBoxCrsTitle.Text = selectedRow[1];
                textBoxInstructor.Text = selectedRow[2];
                textBoxPosition.Text = selectedRow[5];

                DatabaseGateway db = new DatabaseGateway();

                List<List<string>> result = db.executeQuery("SELECT cgpa FROM Students WHERE std_id = @std_id;", new List<string> { "@std_id" }, new List<string> { std_id });

                textBoxCGPA.Text = result[0][0];

                result = db.executeQuery("SELECT grade FROM Students JOIN CoursePassed ON Students.std_id = CoursePassed.std_id JOIN CourseOffered ON CourseOffered.crs_code = CoursePassed.crs_code WHERE Students.std_id = @std_id AND CourseOffered.crs_offered_code = @crs_offered_code;", new List<string> { "@std_id", "@crs_offered_code" }, new List<string> { std_id, selectedRow[0] });

                if (result.Count > 0)
                    textBoxGrade.Text = result[0][0];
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
