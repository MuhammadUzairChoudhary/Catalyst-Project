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
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        public Login()
        {
            InitializeComponent();
        }

        private void BtnClickedLogin(object sender, RoutedEventArgs e)
        {
            if ((usernameField.Text == "") || (passwordField.Text == ""))
            {
                MessageBox.Show("Username or Password cannot be empty", "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                DatabaseGateway db = new DatabaseGateway();
                List<List<string>> result = db.executeQuery("SELECT user_id, role FROM Users WHERE username = @username and @password = @password;", new List<string> { "@username", "@password" }, new List<string> { usernameField.Text, passwordField.Text});

                if (result.Count <= 0)
                {
                    MessageBox.Show("Error! Invalid Username or Password.", "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string id = result[0][0].ToString();
                string role = result[0][1].ToString();

                if (id == "")
                {
                    MessageBox.Show("Error! Invalid Username or Password.", "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }

                else if (role == "STD")
                {
                    StudentPortalHome window = new StudentPortalHome(id);

                    window.Show();

                    this.Close();
                }

                else if (role == "FAC")
                {
                    TeacherPortalHome window = new TeacherPortalHome(id);

                    window.Show();

                    this.Close();
                }
                else
                {
                    AdminPortalHome window = new AdminPortalHome(id);

                    window.Show();

                    this.Close();
                }

            }
        }
    }
}