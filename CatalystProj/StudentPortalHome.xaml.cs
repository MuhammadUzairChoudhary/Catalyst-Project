using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Instrumentation;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace CatalystProj
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class StudentPortalHome : Window
    {
        string std_id;
        string name;
        string email;
        string batch;
        string campus;
        string program;
        string cgpa;
        string cnic;
        string dob;

        public StudentPortalHome(string std_id)
        {
            this.std_id = std_id;

            fetchStudentData();

            InitializeComponent();

            updateStudentData();

            // EmailSendingService email = new EmailSenderService();
        }

        private void fetchStudentData()
        {
            DatabaseGateway db = new DatabaseGateway();

            List<List<string>> result = db.executeQuery("SELECT username FROM Users WHERE user_id = @std_id;", new List<string> { "@std_id" }, new List<string> { std_id });

            email = result[0][0];

            result = db.executeQuery("SELECT * FROM Students WHERE std_id = @std_id;", new List<string> { "@std_id" }, new List<string> { std_id });

            name = result[0][1];
            cgpa = result[0][2];
            batch = result[0][3];
            program = result[0][4];
            campus = result[0][5];
            cnic = result[0][6];

            result = db.executeQuery("SELECT FORMAT(CAST(dob AS DATE), 'dd MMMM yyyy') FROM Students WHERE std_id = @std_id;", new List<string> { "@std_id" }, new List<string> { std_id });
            dob = result[0][0];
        }

        private void updateStudentData()
        {
            lblRollNo.Content = std_id;
            lblName.Content = name;
            lblDegree.Content = program;
            lblCampus.Content = campus;
            lblBatch.Content = batch;
            lblDOB.Content = dob;
            lblEmail.Content = email;
            lblCNIC.Content = cnic;
            lblCGPA.Content = cgpa;
        }

        private void BtnClickedPayments(object sender, RoutedEventArgs e)
        {
            this.Content = new StudentPortalPayments(std_id);
        }

        private void BtnClickedCurrentRoles(object sender, RoutedEventArgs e)
        {
            this.Content = new StudentPortalCurrentRoles(std_id);
        }

        private void BtnClickedMyApplications(object sender, RoutedEventArgs e)
        {
            this.Content = new StudentPortalMyApplications(std_id);
        }

        private void BtnClickedApplyForRole(object sender, RoutedEventArgs e)
        {
            this.Content = new StudentPortalApplyForRole(std_id);
        }

        private void BtnClickedLogOut(object sender, RoutedEventArgs e)
        {
            MessageBoxResult output = MessageBox.Show("Are you sure to log out.", "Confirmation Needed", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (output == MessageBoxResult.Yes)
            {
                //this.Content = new Login();
                Login newPage = new Login();
                MainFrame.Navigate(newPage);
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
