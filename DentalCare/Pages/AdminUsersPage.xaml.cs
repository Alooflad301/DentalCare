
using DentalCare.AppData;
using System;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace DentalCare.Pages
{
    public partial class AdminUsersPage : Page
    {
        public AdminUsersPage()
        {
            InitializeComponent();

            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Доступ разрешён только администратору!");
                AppFrame.framemain.Navigate(new CatalogPage());
                return;
            }

            LoadRoles();
            LoadUsers();
        }

        private void LoadRoles()
        {
            var roles = AppConnect.DentalCareBD.Roles.ToList();

            RoleComboBox.ItemsSource = roles;
            RoleColumn.ItemsSource = roles;
        }

        private void LoadUsers()
        {
            UsersDataGrid.ItemsSource = AppConnect.DentalCareBD.Users
                .ToList();
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var address = new MailAddress(email);
                return address.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void AddUserButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!CurrentUser.IsAdmin)
                {
                    MessageBox.Show("Недостаточно прав!");
                    return;
                }

                string fullName = FullNameBox.Text.Trim();
                string email = EmailBox.Text.Trim();
                string phone = PhoneBox.Text.Trim();
                string password = PasswordBox.Password;
                var selectedRole = RoleComboBox.SelectedItem as Roles;

                if (string.IsNullOrWhiteSpace(fullName) ||
                    string.IsNullOrWhiteSpace(email) ||
                    string.IsNullOrWhiteSpace(phone) ||
                    string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Заполните все поля!");
                    return;
                }

                if (!IsValidEmail(email))
                {
                    MessageBox.Show("Введите корректный email!");
                    return;
                }

                if (!Regex.IsMatch(phone, @"^\+?[0-9\s()\-]{10,20}$"))
                {
                    MessageBox.Show("Введите корректный номер телефона!");
                    return;
                }

                if (password.Length < 8)
                {
                    MessageBox.Show("Пароль должен содержать не менее 8 символов!");
                    return;
                }

                if (selectedRole == null)
                {
                    MessageBox.Show("Выберите роль пользователя!");
                    return;
                }

                if (AppConnect.DentalCareBD.Users.Any(
                    x => x.Email == email || x.Phone == phone))
                {
                    MessageBox.Show("Пользователь с таким email или телефоном уже существует!");
                    return;
                }

                Users newUser = new Users
                {
                    FullName = fullName,
                    Email = email,
                    Phone = phone,
                    PasswordHash = PasswordHelper.HashPassword(password),
                    RoleID = selectedRole.ID,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                };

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

                MessageBox.Show("Пользователь успешно добавлен!");

                FullNameBox.Clear();
                EmailBox.Clear();
                PhoneBox.Clear();
                PasswordBox.Clear();
                RoleComboBox.SelectedIndex = -1;

                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления пользователя: " + ex.Message);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!CurrentUser.IsAdmin)
                {
                    MessageBox.Show("Недостаточно прав!");
                    return;
                }

                UsersDataGrid.CommitEdit(DataGridEditingUnit.Cell, true);
                UsersDataGrid.CommitEdit(DataGridEditingUnit.Row, true);

                var users = UsersDataGrid.ItemsSource.Cast<Users>().ToList();

                foreach (var user in users)
                {
                    user.FullName = user.FullName == null ? null : user.FullName.Trim();
                    user.Email = user.Email == null ? null : user.Email.Trim();
                    user.Phone = user.Phone == null ? null : user.Phone.Trim();

                    if (user.ID == CurrentUser.User.ID)
                    {
                        var entry = AppConnect.DentalCareBD.Entry(user);
                        int originalRoleID = Convert.ToInt32(entry.OriginalValues["RoleID"]);
                        bool originalIsActive = Convert.ToBoolean(entry.OriginalValues["IsActive"]);

                        if (user.RoleID != originalRoleID || user.IsActive != originalIsActive || !user.IsActive)
                        {
                            MessageBox.Show("Нельзя изменить собственную роль или отключить свою учётную запись!");
                            return;
                        }
                    }

                    if (string.IsNullOrWhiteSpace(user.FullName) ||
                        string.IsNullOrWhiteSpace(user.Email) ||
                        string.IsNullOrWhiteSpace(user.Phone))
                    {
                        MessageBox.Show("ФИО, email и телефон не могут быть пустыми!");
                        return;
                    }

                    if (!IsValidEmail(user.Email))
                    {
                        MessageBox.Show("Некорректный email у пользователя: " + user.FullName);
                        return;
                    }

                    if (!Regex.IsMatch(user.Phone, @"^\+?[0-9\s()\-]{10,20}$"))
                    {
                        MessageBox.Show("Некорректный телефон у пользователя: " + user.FullName);
                        return;
                    }

                    bool duplicateEmail = users.Any(x =>
                        x.ID != user.ID && x.Email == user.Email);

                    bool duplicatePhone = users.Any(x =>
                        x.ID != user.ID && x.Phone == user.Phone);

                    if (duplicateEmail || duplicatePhone)
                    {
                        MessageBox.Show("Email и телефон должны быть уникальными!");
                        return;
                    }

                    if (!AppConnect.DentalCareBD.Roles.Any(
                        x => x.ID == user.RoleID))
                    {
                        MessageBox.Show("Выбрана несуществующая роль!");
                        return;
                    }
                }

                using (var transaction = AppConnect.DentalCareBD.Database.BeginTransaction())
                {
                    try
                    {
                        foreach (var user in users)
                        {
                            bool patientExists = AppConnect.DentalCareBD.Patients
                                .Any(x => x.UserID == user.ID);

                            if (!patientExists)
                            {
                                AppConnect.DentalCareBD.Patients.Add(new Patients { UserID = user.ID });
                            }
                        }

                        AppConnect.DentalCareBD.SaveChanges();
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }

                MessageBox.Show("Изменения пользователей успешно сохранены!");
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения пользователей: " + ex.Message);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
            LoadRoles();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.framemain.Navigate(new CatalogPage());
        }
        private void DeleteUserButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!CurrentUser.IsAdmin)
                {
                    MessageBox.Show("Удалять пользователей может только администратор!");
                    return;
                }

                var selectedUser = UsersDataGrid.SelectedItem as Users;

                if (selectedUser == null)
                {
                    MessageBox.Show("Сначала выберите пользователя!");
                    return;
                }

                if (selectedUser.ID == CurrentUser.User.ID)
                {
                    MessageBox.Show("Нельзя удалить собственную учётную запись!");
                    return;
                }

                var result = MessageBox.Show(
                    "Вы действительно хотите удалить пользователя " + selectedUser.FullName + "?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                    return;

                var patient = AppConnect.DentalCareBD.Patients
                    .FirstOrDefault(x => x.UserID == selectedUser.ID);

                if (patient != null)
                {
                    bool hasOrders = AppConnect.DentalCareBD.Orders
                        .Any(x => x.PatientID == patient.ID);

                    bool hasAppointments = AppConnect.DentalCareBD.Appointments
                        .Any(x => x.PatientID == patient.ID);

                    bool hasMedicalRecords = AppConnect.DentalCareBD.MedicalRecords
                        .Any(x => x.PatientID == patient.ID);

                    if (hasOrders || hasAppointments || hasMedicalRecords)
                    {
                        MessageBox.Show(
                            "Невозможно удалить пользователя, так как у него есть связанные заказы, приёмы или медицинские записи.\n\n" +
                            "Вы можете отключить его учётную запись, изменив поле «Активен».",
                            "Удаление невозможно",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);

                        return;
                    }
                }

                using (var transaction = AppConnect.DentalCareBD.Database.BeginTransaction())
                {
                    try
                    {
                        if (patient != null)
                        {
                            var cart = AppConnect.DentalCareBD.Carts
                                .FirstOrDefault(x => x.PatientID == patient.ID);

                            if (cart != null)
                            {
                                var cartItems = AppConnect.DentalCareBD.CartItems
                                    .Where(x => x.CartID == cart.ID)
                                    .ToList();

                                AppConnect.DentalCareBD.CartItems.RemoveRange(cartItems);
                                AppConnect.DentalCareBD.Carts.Remove(cart);
                            }

                            AppConnect.DentalCareBD.Patients.Remove(patient);
                        }

                        AppConnect.DentalCareBD.Users.Remove(selectedUser);
                        AppConnect.DentalCareBD.SaveChanges();

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }

                MessageBox.Show("Пользователь успешно удалён!");

                LoadUsers();
            }
            catch (Exception ex)
            {
                foreach (var entry in AppConnect.DentalCareBD.ChangeTracker.Entries()
                    .Where(x => x.State == System.Data.Entity.EntityState.Deleted).ToList())
                {
                    entry.State = System.Data.Entity.EntityState.Unchanged;
                }

                MessageBox.Show("Ошибка удаления пользователя: " + ex.Message);
            }
        }
    }
}
