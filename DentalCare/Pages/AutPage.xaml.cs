using DentalCare.AppData;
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

namespace DentalCare.Pages
{
    /// <summary>
    /// Логика взаимодействия для AutPage.xaml
    /// </summary>
    public partial class AutPage : Page
    {
        public AutPage()
        {
            InitializeComponent();
        }

        private void AutButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string login = LoginText.Text.Trim();
                string password = PasswordBox.Password;

                if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var userobj = AppConnect.DentalCareBD.Users.FirstOrDefault(x => (x.Email == login || x.Phone == login) && x.IsActive == true);

                if (userobj == null || !PasswordHelper.VerifyPassword(password, userobj.PasswordHash))
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var patient = AppConnect.DentalCareBD.Patients
                    .FirstOrDefault(x => x.UserID == userobj.ID);

                if (patient == null)
                {
                    patient = new Patients { UserID = userobj.ID };
                    AppConnect.DentalCareBD.Patients.Add(patient);
                    AppConnect.DentalCareBD.SaveChanges();
                }

                CurrentUser.User = userobj;

                MessageBox.Show("Добро пожаловать, " + userobj.FullName + "!", "Успешная авторизация", MessageBoxButton.OK, MessageBoxImage.Information);

                AppFrame.framemain.Navigate(new CatalogPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка авторизации: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.framemain.Navigate(new RegisterPage());
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser.User = null;
            AppFrame.framemain.Navigate(new CatalogPage());
        }
    }
}
