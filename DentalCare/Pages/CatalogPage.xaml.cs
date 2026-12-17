using DentalCare.AppData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Windows.Media.Imaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DentalCare.Pages
{
    /// <summary>
    /// Логика взаимодействия для CatalogPage.xaml
    /// </summary>
    public partial class CatalogPage : Page
    {
        public CatalogPage()
        {
            InitializeComponent();
            Fill();
            UpdateButtons();
            ListCatalog.ItemsSource = ServicesList();
            AdminUsersButton.Visibility = CurrentUser.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            ManagerButton.Visibility = CurrentUser.IsManager || CurrentUser.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            AdminRolesButton.Visibility = CurrentUser.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ServiceImage_ImageFailed(object sender, ExceptionRoutedEventArgs e)
        {
            if (sender is Image image)
            {
                image.Visibility = Visibility.Collapsed;
            }
        }
        public void Fill()
        {
            SortBox.Items.Add("Без сортировки");
            SortBox.Items.Add("Сначала дешёвые");
            SortBox.Items.Add("Сначала дорогие");
            SortBox.Items.Add("По названию А-Я");
            SortBox.Items.Add("По названию Я-А");
            SortBox.SelectedIndex = 0;

            FillBox.Items.Add("Все услуги");
            FillBox.Items.Add("До 1000 рублей");
            FillBox.Items.Add("От 1000 рублей");
            FillBox.SelectedIndex = 0;
        }
        private void AdminUsersButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Доступ разрешён только администратору!");
                return;
            }

            AppFrame.framemain.Navigate(new AdminUsersPage());
        }
        private void AdminRolesButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Доступ разрешён только администратору!");
                return;
            }

            AppFrame.framemain.Navigate(new AdminRolesPage());
        }

        public void UpdateButtons()
        {
            bool isGuest = CurrentUser.User == null;

            LoginButton.Visibility = isGuest ? Visibility.Visible : Visibility.Collapsed;
            ProfileButton.Visibility = isGuest ? Visibility.Collapsed : Visibility.Visible;
            CartButton.Visibility = isGuest ? Visibility.Collapsed : Visibility.Visible;
            HistoryButton.Visibility = isGuest ? Visibility.Collapsed : Visibility.Visible;
            LogoutButton.Visibility = isGuest ? Visibility.Collapsed : Visibility.Visible;
            AddCartButton.Visibility = isGuest ? Visibility.Collapsed : Visibility.Visible;
        }
        private void ServiceImage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Image image = sender as Image;

                var service = image.DataContext as Services;

                if (service == null || string.IsNullOrWhiteSpace(service.PhotoPath))
                    return;

                string path = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    service.PhotoPath.Replace('/', System.IO.Path.DirectorySeparatorChar)
                );

                if (!File.Exists(path))
                    return;

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(path);
                bitmap.EndInit();

                image.Source = bitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки фотографии: " + ex.Message);
            }
        }

        public Services[] ServicesList()
        {
            try
            {
                var services = AppConnect.DentalCareBD.Services.Where(x => x.IsActive == true).ToList();

                if (!string.IsNullOrWhiteSpace(StrText.Text))
                {
                    string search = StrText.Text.ToLower();
                    services = services.Where(x => x.Name.ToLower().Contains(search) || (x.Description != null && x.Description.ToLower().Contains(search))).ToList();
                }

                if (FillBox.SelectedIndex == 1)
                {
                    services = services.Where(x => x.Price < 1000).ToList();
                }
                else if (FillBox.SelectedIndex == 2)
                {
                    services = services.Where(x => x.Price >= 1000).ToList();
                }

                switch (SortBox.SelectedIndex)
                {
                    case 1:
                        services = services.OrderBy(x => x.Price).ToList();
                        break;
                    case 2:
                        services = services.OrderByDescending(x => x.Price).ToList();
                        break;
                    case 3:
                        services = services.OrderBy(x => x.Name).ToList();
                        break;
                    case 4:
                        services = services.OrderByDescending(x => x.Name).ToList();
                        break;
                }

                QnText.Text = "Найдено услуг: " + services.Count;
                return services.ToArray();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки каталога: " + ex.Message);
                return new Services[0];
            }
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded && SortBox.SelectedIndex >= 0)
                ListCatalog.ItemsSource = ServicesList();
        }

        private void FillBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded && FillBox.SelectedIndex >= 0)
                ListCatalog.ItemsSource = ServicesList();
        }

        private void StrText_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded)
                ListCatalog.ItemsSource = ServicesList();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.framemain.Navigate(new AutPage());
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.framemain.Navigate(new ProfilePage());
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.framemain.Navigate(new CartPage());
        }
        private void ManagerButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CurrentUser.IsManager && !CurrentUser.IsAdmin)
            {
                MessageBox.Show("У вас нет доступа к панели менеджера!");
                return;
            }

            AppFrame.framemain.Navigate(new ManagerPage());
        }

        private void HistoryButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.User == null)
            {
                MessageBox.Show("Для просмотра истории заказов необходимо войти в систему!");
                return;
            }

            AppFrame.framemain.Navigate(new OrderHistoryPage());
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser.User = null;
            AppFrame.framemain.Navigate(new AutPage());
        }

        private void PriceText_Loaded(object sender, RoutedEventArgs e)
        {
            TextBlock priceText = sender as TextBlock;
            Services service = priceText.DataContext as Services;

            if (service != null)
            {
                if (service.Price > 1000)
                    priceText.Foreground = Brushes.DarkRed;
                else
                    priceText.Foreground = Brushes.DodgerBlue;

                if (!service.IsActive)
                    priceText.Opacity = 0.5;
            }
        }
        private void DiscountPanel_Loaded(object sender, RoutedEventArgs e)
        {
            StackPanel panel = sender as StackPanel;

            if (panel == null)
                return;

            Services service = panel.DataContext as Services;

            if (service == null)
            {
                panel.Visibility = Visibility.Collapsed;
                return;
            }

            decimal oldPrice = Convert.ToDecimal(service.OldPrice);
            decimal price = Convert.ToDecimal(service.Price);
            decimal discount = Convert.ToDecimal(service.DiscountPercent);

            if (oldPrice > price && discount > 0)
            {
                panel.Visibility = Visibility.Visible;
            }
            else
            {
                panel.Visibility = Visibility.Collapsed;
            }
        }

        private void AddCartButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CurrentUser.User == null)
                {
                    MessageBox.Show("Для добавления услуги в корзину необходимо войти в систему.");
                    return;
                }

                var selectedService = ListCatalog.SelectedItem as Services;

                if (selectedService == null)
                {
                    MessageBox.Show("Выберите услугу!");
                    return;
                }

                var patient = AppConnect.DentalCareBD.Patients.FirstOrDefault(x => x.UserID == CurrentUser.User.ID);

                if (patient == null)
                {
                    MessageBox.Show("Профиль пациента не найден!");
                    return;
                }

                var cart = AppConnect.DentalCareBD.Carts.FirstOrDefault(x => x.PatientID == patient.ID);

                if (cart == null)
                {
                    cart = new Carts();
                    cart.PatientID = patient.ID;
                    cart.CreatedAt = DateTime.Now;
                    AppConnect.DentalCareBD.Carts.Add(cart);
                    AppConnect.DentalCareBD.SaveChanges();
                }

                var cartItem = AppConnect.DentalCareBD.CartItems.FirstOrDefault(x => x.CartID == cart.ID && x.ServiceID == selectedService.ID);

                if (cartItem != null)
                {
                    cartItem.Quantity++;
                }
                else
                {
                    cartItem = new CartItems();
                    cartItem.CartID = cart.ID;
                    cartItem.ServiceID = selectedService.ID;
                    cartItem.Quantity = 1;
                    AppConnect.DentalCareBD.CartItems.Add(cartItem);
                }

                AppConnect.DentalCareBD.SaveChanges();

                MessageBox.Show("Услуга добавлена в корзину!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления в корзину: " + ex.Message);
            }
        }
    }
}
