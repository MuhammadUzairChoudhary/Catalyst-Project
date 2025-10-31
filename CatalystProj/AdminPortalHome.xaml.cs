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
using System.Windows.Shapes;

namespace CatalystProj
{
    /// <summary>
    /// Interaction logic for AdminPortalHome.xaml
    /// </summary>
    public partial class AdminPortalHome : Window
    {
        string admin_id = "";
        public AdminPortalHome(string admin_id)
        {
            InitializeComponent();
            this.admin_id = admin_id;
        }

        private void BtnClickedPayments(object sender, RoutedEventArgs e)
        {
            this.Content = new AdminPortalPayments(admin_id);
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
            this.Content = new AdminPortalReceivedApplications(admin_id);
        }
    }
}
