using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DentalCare.AppData;

namespace DentalCare.Pages
{
    public partial class AdminRolesPage : Page
    {
        public AdminRolesPage()
        {
            InitializeComponent();

            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Доступ разрешён только администратору!");
                AppFrame.framemain.Navigate(new CatalogPage());
                return;
            }

            LoadRoles();
        }

        private void LoadRoles()
        {
            AppConnect.DentalCareBD.Roles.ToList();
            RolesDataGrid.ItemsSource = AppConnect.DentalCareBD.Roles.Local.ToList();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!CurrentUser.IsAdmin)
                {
                    MessageBox.Show("Добавлять роли может только администратор!");
                    return;
                }

                var newRole = new Roles();
                newRole.RoleName = "Новая роль";

                AppConnect.DentalCareBD.Roles.Add(newRole);
                LoadRoles();

                MessageBox.Show("Роль добавлена. Измените её название и нажмите «Сохранить».");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления роли: " + ex.Message);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!CurrentUser.IsAdmin)
                {
                    MessageBox.Show("Изменять роли может только администратор!");
                    return;
                }

                RolesDataGrid.CommitEdit(DataGridEditingUnit.Cell, true);
                RolesDataGrid.CommitEdit(DataGridEditingUnit.Row, true);

                var roles = AppConnect.DentalCareBD.Roles.Local.ToList();

                foreach (var role in roles)
                {
                    if (string.IsNullOrWhiteSpace(role.RoleName))
                    {
                        MessageBox.Show("Название роли не может быть пустым!");
                        return;
                    }

                    var entry = AppConnect.DentalCareBD.Entry(role);
                    string oldName = entry.State == System.Data.Entity.EntityState.Added
                        ? null
                        : Convert.ToString(entry.OriginalValues["RoleName"]);

                    if ((oldName == "Пользователь" || oldName == "Менеджер" || oldName == "Администратор") &&
                        oldName != role.RoleName.Trim())
                    {
                        MessageBox.Show("Нельзя переименовывать системные роли: Пользователь, Менеджер и Администратор!");
                        return;
                    }
                }

                bool duplicates = roles
                    .GroupBy(x => x.RoleName.Trim().ToLower())
                    .Any(x => x.Count() > 1);

                if (duplicates)
                {
                    MessageBox.Show("Роли с одинаковыми названиями недопустимы!");
                    return;
                }

                foreach (var role in roles)
                    role.RoleName = role.RoleName.Trim();

                AppConnect.DentalCareBD.SaveChanges();

                MessageBox.Show("Изменения сохранены!");
                LoadRoles();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения ролей: " + ex.Message);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!CurrentUser.IsAdmin)
                {
                    MessageBox.Show("Удалять роли может только администратор!");
                    return;
                }

                var role = RolesDataGrid.SelectedItem as Roles;
                if (role == null)
                {
                    MessageBox.Show("Выберите роль для удаления!");
                    return;
                }

                var roleEntry = AppConnect.DentalCareBD.Entry(role);
                string originalRoleName = roleEntry.State == System.Data.Entity.EntityState.Added
                    ? null
                    : Convert.ToString(roleEntry.OriginalValues["RoleName"]);

                if (role.RoleName == "Пользователь" || role.RoleName == "Менеджер" || role.RoleName == "Администратор" ||
                    originalRoleName == "Пользователь" || originalRoleName == "Менеджер" || originalRoleName == "Администратор")
                {
                    MessageBox.Show("Системные роли удалять нельзя!");
                    return;
                }

                if (AppConnect.DentalCareBD.Users.Any(x => x.RoleID == role.ID))
                {
                    MessageBox.Show("Нельзя удалить роль, так как она назначена одному или нескольким пользователям!");
                    return;
                }

                if (MessageBox.Show("Удалить выбранную роль?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                    return;

                AppConnect.DentalCareBD.Roles.Remove(role);
                AppConnect.DentalCareBD.SaveChanges();
                LoadRoles();
                MessageBox.Show("Роль удалена!");
            }
            catch (Exception ex)
            {
                if (RolesDataGrid.SelectedItem != null)
                {
                    var entry = AppConnect.DentalCareBD.Entry(RolesDataGrid.SelectedItem);
                    if (entry.State == System.Data.Entity.EntityState.Deleted)
                        entry.State = System.Data.Entity.EntityState.Unchanged;
                }
                MessageBox.Show("Ошибка удаления роли: " + ex.Message);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.framemain.Navigate(new CatalogPage());
        }
    }
}
