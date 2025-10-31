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
    /// Interaction logic for TeacherPortalViewEvaluation.xaml
    /// </summary>
    public partial class TeacherPortalViewEvaluations : Page
    {
        string fac_id = "";
        public TeacherPortalViewEvaluations(string fac_id)
        {
            InitializeComponent();
            this.fac_id = fac_id;
        }

        private void BtnClickedDeclineRequest(object sender, RoutedEventArgs e)
        {

        }

        private void BtnClickedAcceptRequest(object sender, RoutedEventArgs e)
        {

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

        private void BtnClickedSemesterControl(object sender, RoutedEventArgs e)
        {
            TeacherPortalSemesterControl newPage = new TeacherPortalSemesterControl(fac_id);
            MainFrame.Navigate(newPage);
        }

        private void BtnClickedApplications(object sender, RoutedEventArgs e)
        {
            TeacherPortalReceivedApplications newPage = new TeacherPortalReceivedApplications(fac_id);
            MainFrame.Navigate(newPage);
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
    }
}
