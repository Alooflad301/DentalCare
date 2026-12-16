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
    /// Логика взаимодействия для CheckoutPage.xaml
    /// </summary>
    public partial class CheckoutPage : Page
    {
        private Carts currentCart;
        private Patients currentPatient;

        public CheckoutPage()
        {
            InitializeComponent();
            LoadCheckout();
        }

        private void LoadCheckout()
        {
            try
            {
                if (CurrentUser.User == null)
                {
                    MessageBox.Show("Для оформления заказа необходимо войти в систему!");
                    AppFrame.framemain.Navigate(new AutPage());
                    return;
                }

                currentPatient = AppConnect.DentalCareBD.Patients
                    .FirstOrDefault(x => x.UserID == CurrentUser.User.ID);

                if (currentPatient == null)
                {
                    MessageBox.Show("Профиль пациента не найден!");
                    AppFrame.framemain.Navigate(new CatalogPage());
                    return;
                }

                currentCart = AppConnect.DentalCareBD.Carts
                    .FirstOrDefault(x => x.PatientID == currentPatient.ID);

                if (currentCart == null)
                {
                    MessageBox.Show("Корзина пуста!");
                    AppFrame.framemain.Navigate(new CartPage());
                    return;
                }

                var items = AppConnect.DentalCareBD.CartItems
                    .Where(x => x.CartID == currentCart.ID).ToList();

                if (items.Count == 0)
                {
                    MessageBox.Show("Ваша корзина пуста!");
                    AppFrame.framemain.Navigate(new CartPage());
                    return;
                }

                CheckoutList.ItemsSource = items;

                decimal total = 0;

                foreach (var item in items)
                {
                    total += item.Services.Price * item.Quantity;
                }

                TotalText.Text = "Итого: " + total.ToString("N2") + " руб.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заказа: " + ex.Message);
            }
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (currentCart == null || currentPatient == null)
                    return;

                if (!CashRadio.IsChecked.Value && !CardRadio.IsChecked.Value)
                {
                    MessageBox.Show("Выберите способ оплаты!");
                    return;
                }

                var cartItems = AppConnect.DentalCareBD.CartItems
                    .Where(x => x.CartID == currentCart.ID).ToList();

                if (cartItems.Count == 0)
                {
                    MessageBox.Show("Корзина пуста!");
                    AppFrame.framemain.Navigate(new CartPage());
                    return;
                }

                var status = AppConnect.DentalCareBD.OrderStatuses
                    .FirstOrDefault(x => x.Name == "Новый");

                if (status == null)
                {
                    MessageBox.Show("В базе данных не найден статус заказа «Новый»!");
                    return;
                }

                string paymentName = CashRadio.IsChecked == true ? "Наличные" : "Банковская карта";

                var paymentMethod = AppConnect.DentalCareBD.PaymentMethods
                    .FirstOrDefault(x => x.Name == paymentName);

                if (paymentMethod == null)
                {
                    MessageBox.Show("Выбранный способ оплаты не найден в базе данных!");
                    return;
                }

                decimal total = 0;

                foreach (var item in cartItems)
                {
                    var service = AppConnect.DentalCareBD.Services
                        .FirstOrDefault(x => x.ID == item.ServiceID);

                    if (service == null || !service.IsActive || item.Quantity <= 0)
                    {
                        MessageBox.Show("Одна из услуг больше недоступна. Обновите корзину!");
                        return;
                    }

                    total += service.Price * item.Quantity;
                }

                var result = MessageBox.Show(
                    "Подтвердить заказ на сумму " + total.ToString("N2") +
                    " руб.?\nСпособ оплаты: " + paymentName,
                    "Подтверждение заказа",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                    return;

                using (var transaction = AppConnect.DentalCareBD.Database.BeginTransaction())
                {
                    try
                    {
                        var newOrder = new Orders();
                        newOrder.PatientID = currentPatient.ID;
                        newOrder.OrderStatusID = status.ID;
                        newOrder.CreatedAt = DateTime.Now;
                        newOrder.TotalAmount = total;

                        AppConnect.DentalCareBD.Orders.Add(newOrder);
                        AppConnect.DentalCareBD.SaveChanges();

                        foreach (var item in cartItems)
                        {
                            var service = AppConnect.DentalCareBD.Services
                                .First(x => x.ID == item.ServiceID);

                            var orderItem = new OrderItems();
                            orderItem.OrderID = newOrder.ID;
                            orderItem.ServiceID = service.ID;
                            orderItem.Quantity = item.Quantity;
                            orderItem.UnitPrice = service.Price;

                            AppConnect.DentalCareBD.OrderItems.Add(orderItem);
                        }

                        AppConnect.DentalCareBD.Payments.Add(new Payments
                        {
                            OrderID = newOrder.ID,
                            PaymentMethodID = paymentMethod.ID,
                            Amount = total,
                            PaidAt = DateTime.Now
                        });

                        AppConnect.DentalCareBD.CartItems.RemoveRange(cartItems);

                        AppConnect.DentalCareBD.SaveChanges();

                        transaction.Commit();

                        MessageBox.Show(
                            "Заказ №" + newOrder.ID + " успешно оформлен!\n" +
                            "Способ оплаты: " + paymentName +
                            "\nОплатить заказ можно в клинике.",
                            "Заказ оформлен",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

                        AppFrame.framemain.Navigate(new CartPage());
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка оформления заказа: " + ex.Message);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.framemain.Navigate(new CartPage());
        }
    }
}