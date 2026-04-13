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
using WpfApp1.DataApp;


namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            FrameObject.s_frameMain = MainFrame;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string inputLogin = Login.Text.Trim();
            string inputPass = Password.Password;

            if (string.IsNullOrEmpty(inputLogin) && string.IsNullOrEmpty(inputPass))
            {
                MessageBox.Show("не заполнены оба поля");
                return;
            }

            if(string.IsNullOrEmpty(inputLogin))
            {
                MessageBox.Show("не заполнен логин");
                return;
            }

            if (string.IsNullOrEmpty(inputPass))
            {
                MessageBox.Show("не заполнен пароль");
            }

            var db = ConnectObject.GetConnect();
            var user = db.Users.FirstOrDefault(u => u.UserLogin == inputLogin);

            if (user != null)
            {
                if (user.IsBlocked == true)
                {
                    MessageBox.Show("вы заблокированы, обратитесь к администратору");
                }

                if (user.UserPassword == inputPass)
                {
                    user.Attempts = 0;
                    db.SaveChanges();

                    MessageBox.Show("успешный вход");

                    var userRole = db.Roles.FirstOrDefault(r => r.RoleID == user.RoleID);

                    string role = userRole?.RoleName?.Trim().ToLower() ?? "без роли";

                    if (role == "администратор") 
                    { 
                        MainFrame.Visibility = Visibility.Visible;
                        FrameObject.s_frameMain.Navigate(new AdminPage());

                    }
                    else 
                    {
                        MessageBox.Show($"вы вошли как: {role}");
                    }
                }
                else
                {
                    user.Attempts++;
                    if (user.Attempts >= 3)
                    {
                        user.IsBlocked= true;
                    }
                    else
                    {
                        MessageBox.Show("неверный пароль");
                    }
                    db.SaveChanges();
                }

            }
            else
            {
                MessageBox.Show("неверен логин или пароль");
            }
        }

        private void loginbox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (Login.Text == "Логин")
            {
                Login.Text = "";
                Login.Foreground = Brushes.Black;
            }
        }

        private void loginbox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (Login.Text == "Логин")
            {
                Login.Foreground= Brushes.Gray;
            }
        }

        private void passwordbox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (Password.Password == "Пароль")
            {
                Password.Password = "";
                Password.Foreground = Brushes.Black;
            }
        }

        private void passwordbox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (Password.Password == "Пароль")
            {
                Password.Foreground= Brushes.Gray;
            }
        }
    }
}
