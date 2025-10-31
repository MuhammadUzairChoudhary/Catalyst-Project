using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
    /// Interaction logic for StudentPortalAddEvaluation.xaml
    /// </summary>
    /// 
    public partial class StudentPortalAddEvaluation : Page
    {
        string std_id;
        string crs_id;
        int total_marks;
        string title;
        Dictionary<string, int> marks = new Dictionary<string, int>();
        List<List<string>> std_marks_data;

        public StudentPortalAddEvaluation(string std_id, string crs_id)
        {
            this.std_id = std_id;
            InitializeComponent();
            this.crs_id = crs_id;

            txtName.IsReadOnly = true;
            txtRollNo.IsReadOnly = true;

            DatabaseGateway db = new DatabaseGateway();

            List<List<string>> result = db.executeQuery("SELECT crs_name, credit_hrs FROM Course JOIN CourseOffered ON Course.crs_code = CourseOffered.crs_code WHERE CourseOffered.crs_offered_code = @crs_code;", new List<string> { "@crs_code" }, new List<string> { crs_id });

            lblCourseCode.Content = crs_id;
            lblCourseName.Content = result[0][0];
            lblCreditHours.Content = result[0][1];

            BtnAddMarks.IsEnabled = false;
            BtnAddMarks.Opacity = 0.2;

            EvaluationsGrid.Items.Clear();
        }

        private void modifyGridColumns()
        {
            int i = 0;
            foreach (var column in EvaluationsGrid.Columns)
            {
                if (column is DataGridBoundColumn boundColumn)
                {
                    boundColumn.Binding = new Binding($"[{i}]");
                    i++;
                }
            }
        }

        private void populateDictionary(List<List<string>> result)
        {
            foreach (List<string> key in result)
            {
                marks[key[0]] = -1;
            }
        }

        private void EvaluationsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DataGrid dataGrid = sender as DataGrid;
            if (dataGrid != null && dataGrid.SelectedItem != null)
            {
                var selectedRow = (dynamic)dataGrid.SelectedItem;

                txtRollNo.Text = selectedRow[0];
                txtName.Text = selectedRow[1];
                txtObtMarks.Text = selectedRow[2];

                BtnProceed.IsEnabled = true;
                BtnProceed.Opacity = 1;

                if (selectedRow[0] != "")
                {
                    BtnAddMarks.IsEnabled = true;
                    BtnAddMarks.Opacity = 1;
                }
            }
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

        private void createAssessment()
        {
            DatabaseGateway db = new DatabaseGateway();

            List<List<string>> result = db.executeQuery("SELECT s.std_id, std_name FROM CourseEnrollment ce JOIN Students s ON s.std_id = ce.std_id WHERE ce.crs_offered_code = @crs_code;", new List<string> { "@crs_code" }, new List<string> { crs_id });

            populateDictionary(result);

            foreach (var row in result)
            {
                row.Add("");
            }
            std_marks_data = result;

            modifyGridColumns();

            foreach (var row in result)
            {
                EvaluationsGrid.Items.Add(row);
            }
        }

        private void BtnClickedCreateAssessment(object sender, RoutedEventArgs e)
        {
            int number;

            if (txtTotalMarks.Text == "")
            {
                MessageBox.Show("Please enter a value in total marks field.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else if (txtTitle.Text == "")
            {
                MessageBox.Show("Please enter a value in title field.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else if (int.TryParse(txtTotalMarks.Text, out number))
            {
                if (number <= 0)
                {
                    MessageBox.Show("Please enter a valid value total marks field.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    BtnCreateAssessment.IsEnabled= false;
                    BtnCreateAssessment.Opacity= 0.2;

                    total_marks = number;
                    txtTotalMarks.IsReadOnly = true;

                    title = txtTitle.Text;
                    txtTitle.IsReadOnly = true;

                    createAssessment();
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid value total marks field.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void insertMarks()
        {
            DatabaseGateway db = new DatabaseGateway();

            foreach (var pair in marks)
            {
                if (pair.Value == -1)
                {
                    db.executeNonQuery("INSERT INTO Marks (crs_offering_code, std_id, assesment_name, obtained_marks, total_marks, is_approved) VALUES (@crs_id, @std_id, @name, @obt_marks, @total_marks, @is_approved);",
                                       new List<string> { "@crs_id", "@std_id", "@name", "@obt_marks", "@total_marks", "@is_approved" },
                                       new List<string> { crs_id, pair.Key, txtTitle.Text, "0", txtTotalMarks.Text, "0" });
                }
                else
                {
                    db.executeNonQuery("INSERT INTO Marks (crs_offering_code, std_id, assesment_name, obtained_marks, total_marks, is_approved) VALUES (@crs_id, @std_id, @name, @obt_marks, @total_marks, @is_approved);",
                                       new List<string> { "@crs_id", "@std_id", "@name", "@obt_marks", "@total_marks", "@is_approved" },
                                       new List<string> { crs_id, pair.Key, txtTitle.Text, pair.Value.ToString(), txtTotalMarks.Text, "0" });
                }
            }

            MessageBox.Show("Student Marks Inserted Sucessfully.", "Request Submitted", MessageBoxButton.OK, MessageBoxImage.Information);

            StudentPortalAddEvaluation newPage = new StudentPortalAddEvaluation(std_id, crs_id);
            MainFrame.Navigate(newPage);
        }

        private void BtnClickedSendEvaluation(object sender, RoutedEventArgs e)
        {
            foreach (var pair in marks)
            {
                if (pair.Value == -1)
                {
                    MessageBoxResult _output = MessageBox.Show("The marks of some students are not specified. Do you want to set them to 0?", "Confirmation Needed", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (_output == MessageBoxResult.Yes)
                    {
                        insertMarks();
                    }
                    return;
                }
            }
            MessageBoxResult output = MessageBox.Show("Are you sure to insert student marks?", "Confirmation Needed", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (output == MessageBoxResult.Yes)
            {
                insertMarks();
            }
        }

        private void BtnClickedAddMarks(object sender, RoutedEventArgs e)
        {
            int number;

            if (txtRollNo.Text == "")
            {
                MessageBox.Show("An error has occured. Unable to fetch student roll no.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            else if (int.TryParse(txtObtMarks.Text, out number))
            {
                if (number < 0 || number > total_marks)
                {
                    MessageBox.Show("Obtained Marks must be in the range 0 to " + total_marks + " .", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                marks[txtRollNo.Text] = number;

                EvaluationsGrid.Items.Clear();

                foreach (var row in std_marks_data)
                {
                    if (row[0] == txtRollNo.Text)
                    {
                        row[2] = number.ToString();
                    }
                    EvaluationsGrid.Items.Add(row);
                }

                BtnAddMarks.IsEnabled = false;
                BtnAddMarks.Opacity = 0.2;

                txtRollNo.Text = "";
                txtName.Text = "";
                txtObtMarks.Text = "";
            }
            else
            {
                MessageBox.Show("Please enter a valid number in otained marks field.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnClickedApplyForRole(object sender, RoutedEventArgs e)
        {
            StudentPortalApplyForRole newPage = new StudentPortalApplyForRole(std_id);
            MainFrame.Navigate(newPage);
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
