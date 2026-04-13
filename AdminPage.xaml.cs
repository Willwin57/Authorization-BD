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
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                var db = ConnectObject.GetConnect();
                db.ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
                DGridUsers.ItemsSource = db.Users.ToList();
            }
        }

        private void ButtonAddUser_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("добавление пользователя");
        }

        private void ButtonEditUser_Click(object sender, RoutedEventArgs e)
        {
            var userForEdit = (sender as Button).DataContext as User;

            if (userForEdit != null)
            {
                MessageBox.Show($"редактирование: {userForEdit.FirstName}");
            }
        }

        private void ButtonExit_Click(object sender, RoutedEventArgs e)
        {
            FrameObject.s_frameMain.Content = null;
            FrameObject.s_frameMain.Visibility = Visibility.Collapsed;
        }
    }
}
