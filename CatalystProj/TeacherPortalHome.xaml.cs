using Microsoft.IdentityModel.Tokens;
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
    /// Interaction logic for TeacherPortalHome.xaml
    /// </summary>
    public partial class TeacherPortalHome : Window
    {
        string fac_id = "";
        public TeacherPortalHome(string fac_id)
        {
            InitializeComponent();
            this.fac_id = fac_id;

            DatabaseGateway db = new DatabaseGateway();

            List<List<string>> result = db.executeQuery("SELECT fac_id, fac_name, cnic, designation, specialization, FORMAT(dateOfJoining, 'dd-MM-yyyy'), username FROM Faculty JOIN Users ON Faculty.fac_id = Users.user_id WHERE fac_id = @fac_id;", new List<string> { "@fac_id" }, new List<string> { fac_id });

            lblFacId.Content = fac_id;
            lblName.Content = result[0][1];
            lblCNIC.Content = result[0][2];
            lblDesignation.Content = result[0][3];
            lblSpecialization.Content = result[0][4];
            lblDateOfJoining.Content = result[0][5];
            lblEmail.Content = result[0][6];
        }

        private void BtnClickedApplications(object sender, RoutedEventArgs e)
        {
            this.Content = new TeacherPortalReceivedApplications(fac_id);
        }

        private void BtnClickedSemesterControl(object sender, RoutedEventArgs e)
        {
            this.Content = new TeacherPortalSemesterControl(fac_id);
        }

        private void BtnClickedLogOut(object sender, RoutedEventArgs e)
        {
            MessageBoxResult output = MessageBox.Show("Are you sure to log out.", "Confirmation Needed", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (output == MessageBoxResult.Yes)
            {
                this.Content = new Login();
            }
        }

        private void BtnClickedCourses(object sender, RoutedEventArgs e)
        {
            this.Content = new TeacherPortalCourses(fac_id);
        }
    }
}
