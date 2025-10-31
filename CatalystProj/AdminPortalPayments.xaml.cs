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
    /// Interaction logic for AdminPortalPayments.xaml
    /// </summary>
    public partial class AdminPortalPayments: Page
    {
        string admin_id = "";
        public AdminPortalPayments(string admin_id)
        {
            InitializeComponent();
            this.admin_id = admin_id;
        }

        private void BtnClickedApplications(object sender, RoutedEventArgs e)
        {
            AdminPortalReceivedApplications newPage = new AdminPortalReceivedApplications(admin_id);
            MainFrame.Navigate(newPage);
        }

        private void BtnClickedApprovePayment(object sender, RoutedEventArgs e)
        {

        }

        private void BtnClickedSetAsPending(object sender, RoutedEventArgs e)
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
    }
}
