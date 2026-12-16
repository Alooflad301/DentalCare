using DentalCare.AppData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для ProfilePage.xaml
    /// </summary>
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();

            if (CurrentUser.User == null)
            {
                MessageBox.Show("Для просмотра профиля необходимо войти в систему.");
                AppFrame.framemain.Navigate(new AutPage());
                return;
            }

            LoadProfile();
        }

        private void LoadProfile()
        {
            var user = CurrentUser.User;
            FullNameText.Text = user.FullName;
            EmailText.Text = user.Email;
            PhoneText.Text = user.Phone;
            RoleText.Text = user.Roles.RoleName;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var user = CurrentUser.User;

                if (user == null)
                {
                    MessageBox.Show("Необходимо войти в систему.");
                    AppFrame.framemain.Navigate(new AutPage());
                    return;
                }

                string fullName = FullNameText.Text.Trim();
                string email = EmailText.Text.Trim();
                string phone = PhoneText.Text.Trim();
                string oldPassword = OldPasswordBox.Password;
                string newPassword = NewPasswordBox.Password;
                string repeatPassword = RepeatPasswordBox.Password;

                if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(phone))
                {
                    MessageBox.Show("Заполните все обязательные поля!");
                    return;
                }

                if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    MessageBox.Show("Введите корректный email!");
                    return;
                }

                if (!Regex.IsMatch(phone, @"^\+?[0-9\s()\-]{10,20}$"))
                {
                    MessageBox.Show("Введите корректный номер телефона!");
                    return;
                }

                if (AppConnect.DentalCareBD.Users.Any(x => x.ID != user.ID && (x.Email == email || x.Phone == phone)))
                {
                    MessageBox.Show("Такой email или телефон уже используется!");
                    return;
                }

                bool changePassword = !string.IsNullOrWhiteSpace(oldPassword) || !string.IsNullOrWhiteSpace(newPassword) || !string.IsNullOrWhiteSpace(repeatPassword);

                if (changePassword)
                {
                    if (string.IsNullOrWhiteSpace(oldPassword) || string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(repeatPassword))
                    {
                        MessageBox.Show("Для смены пароля заполните все три поля!");
                        return;
                    }

                    if (!PasswordHelper.VerifyPassword(oldPassword, user.PasswordHash))
                    {
                        MessageBox.Show("Текущий пароль введён неверно!");
                        return;
                    }

                    if (newPassword.Length < 8)
                    {
                        MessageBox.Show("Новый пароль должен содержать минимум 8 символов!");
                        return;
                    }

                    if (newPassword != repeatPassword)
                    {
                        MessageBox.Show("Новые пароли не совпадают!");
                        return;
                    }

                    user.PasswordHash = PasswordHelper.HashPassword(newPassword);
                }

                user.FullName = fullName;
                user.Email = email;
                user.Phone = phone;

                AppConnect.DentalCareBD.SaveChanges();

                MessageBox.Show("Данные профиля успешно обновлены!");
                LoadProfile();

                OldPasswordBox.Clear();
                NewPasswordBox.Clear();
                RepeatPasswordBox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения профиля: " + ex.Message);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.framemain.Navigate(new CatalogPage());
        }
    }
}