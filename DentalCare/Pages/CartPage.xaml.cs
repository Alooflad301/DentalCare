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
    /// Логика взаимодействия для CartPage.xaml
    /// </summary>
    public partial class CartPage : Page
    {
        private Carts currentCart;

        public CartPage()
        {
            InitializeComponent();

            if (CurrentUser.User == null)
            {
                MessageBox.Show("Для просмотра корзины необходимо войти в систему.");
                AppFrame.framemain.Navigate(new AutPage());
                return;
            }

            LoadCart();
        }

        private void LoadCart()
        {
            try
            {
                var patient = AppConnect.DentalCareBD.Patients.FirstOrDefault(x => x.UserID == CurrentUser.User.ID);

                if (patient == null)
                {
                    MessageBox.Show("Профиль пациента не найден.");
                    return;
                }

                currentCart = AppConnect.DentalCareBD.Carts.FirstOrDefault(x => x.PatientID == patient.ID);

                if (currentCart == null)
                {
                    CartList.ItemsSource = null;
                    TotalText.Text = "Итого: 0 руб.";
                    return;
                }

                CartList.ItemsSource = currentCart.CartItems.ToList();

                decimal total = currentCart.CartItems.Sum(x => x.Services.Price * x.Quantity);
                TotalText.Text = "Итого: " + total.ToString("N2") + " руб.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки корзины: " + ex.Message);
            }
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedItem = CartList.SelectedItem as CartItems;

                if (selectedItem == null)
                {
                    MessageBox.Show("Выберите услугу в корзине!");
                    return;
                }

                int quantity;

                if (!int.TryParse(QuantityText.Text, out quantity) || quantity <= 0)
                {
                    MessageBox.Show("Введите корректное количество больше нуля!");
                    return;
                }

                selectedItem.Quantity = quantity;
                AppConnect.DentalCareBD.SaveChanges();

                QuantityText.Clear();
                LoadCart();

                MessageBox.Show("Количество обновлено!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения количества: " + ex.Message);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedItem = CartList.SelectedItem as CartItems;

                if (selectedItem == null)
                {
                    MessageBox.Show("Выберите услугу для удаления!");
                    return;
                }

                AppConnect.DentalCareBD.CartItems.Remove(selectedItem);
                AppConnect.DentalCareBD.SaveChanges();

                LoadCart();
                MessageBox.Show("Услуга удалена из корзины.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления услуги: " + ex.Message);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.framemain.Navigate(new CatalogPage());
        }


        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CurrentUser.User == null)
                {
                    MessageBox.Show("Для оформления заказа необходимо войти в систему!");
                    return;
                }

                var patient = AppConnect.DentalCareBD.Patients
                    .FirstOrDefault(x => x.UserID == CurrentUser.User.ID);

                if (patient == null)
                {
                    MessageBox.Show("Профиль пациента не найден!");
                    return;
                }

                var cart = AppConnect.DentalCareBD.Carts
                    .FirstOrDefault(x => x.PatientID == patient.ID);

                if (cart == null || !AppConnect.DentalCareBD.CartItems.Any(x => x.CartID == cart.ID))
                {
                    MessageBox.Show("Ваша корзина пуста!");
                    return;
                }

                AppFrame.framemain.Navigate(new CheckoutPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка перехода к оформлению заказа: " + ex.Message);
            }
        }

    }
}