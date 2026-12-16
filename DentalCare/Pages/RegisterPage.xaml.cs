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
    /// Логика взаимодействия для RegisterPage.xaml
    /// </summary>
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }
        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string fullName = FullNameText.Text.Trim();
                string email = EmailText.Text.Trim();
                string phone = PhoneText.Text.Trim();
                string password = PasswordBox.Password;
                string repeatPassword = RepeatPasswordBox.Password;

                if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Заполните все обязательные поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    MessageBox.Show("Введите корректный email!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!Regex.IsMatch(phone, @"^\+?[0-9\s()\-]{10,20}$"))
                {
                    MessageBox.Show("Введите корректный номер телефона!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (password.Length < 8)
                {
                    MessageBox.Show("Пароль должен содержать минимум 8 символов!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (password != repeatPassword)
                {
                    MessageBox.Show("Пароли не совпадают!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (AppConnect.DentalCareBD.Users.Any(x => x.Email == email || x.Phone == phone))
                {
                    MessageBox.Show("Пользователь с таким email или телефоном уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var role = AppConnect.DentalCareBD.Roles.FirstOrDefault(x => x.RoleName == "Пользователь");

                if (role == null)
                {
                    MessageBox.Show("В базе данных не найдена роль Пользователь!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var newUser = new Users();
                newUser.RoleID = role.ID;
                newUser.FullName = fullName;
                newUser.Email = email;
                newUser.Phone = phone;
                newUser.PasswordHash = PasswordHelper.HashPassword(password);
                newUser.CreatedAt = DateTime.Now;
                newUser.IsActive = true;

                Patients newPatient = null;

                using (var transaction = AppConnect.DentalCareBD.Database.BeginTransaction())
                {
                    try
                    {
                        AppConnect.DentalCareBD.Users.Add(newUser);
                        AppConnect.DentalCareBD.SaveChanges();

                        newPatient = new Patients();
                        newPatient.UserID = newUser.ID;
                        AppConnect.DentalCareBD.Patients.Add(newPatient);
                        AppConnect.DentalCareBD.SaveChanges();

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        if (newPatient != null)
                            AppConnect.DentalCareBD.Entry(newPatient).State = System.Data.Entity.EntityState.Detached;
                        AppConnect.DentalCareBD.Entry(newUser).State = System.Data.Entity.EntityState.Detached;
                        throw;
                    }
                }

                MessageBox.Show("Регистрация успешно завершена! Теперь войдите в систему.", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);

                AppFrame.framemain.Navigate(new AutPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка регистрации: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.framemain.Navigate(new AutPage());
        }
    }
}
