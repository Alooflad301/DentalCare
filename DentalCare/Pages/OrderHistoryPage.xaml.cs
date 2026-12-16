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
    /// Логика взаимодействия для OrderHistoryPage.xaml
    /// </summary>
    public partial class OrderHistoryPage : Page
    {
        public OrderHistoryPage()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                if (CurrentUser.User == null)
                {
                    MessageBox.Show("Для просмотра истории заказов необходимо войти в систему!");
                    AppFrame.framemain.Navigate(new AutPage());
                    return;
                }

                var patient = AppConnect.DentalCareBD.Patients
                    .FirstOrDefault(x => x.UserID == CurrentUser.User.ID);

                if (patient == null)
                {
                    MessageBox.Show("Профиль пациента не найден!");
                    return;
                }

                var orders = AppConnect.DentalCareBD.Orders
                    .Where(x => x.PatientID == patient.ID)
                    .OrderByDescending(x => x.CreatedAt)
                    .ToList();

                OrdersList.ItemsSource = orders;

                OrderItemsList.ItemsSource = null;
                PaymentText.Text = "Способ оплаты: не выбран";

                if (orders.Count == 0)
                {
                    MessageBox.Show("У вас пока нет оформленных заказов.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки истории заказов: " + ex.Message);
            }
        }

        private void OrdersList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                var selectedOrder = OrdersList.SelectedItem as Orders;

                if (selectedOrder == null)
                    return;

                var items = AppConnect.DentalCareBD.OrderItems
                    .Where(x => x.OrderID == selectedOrder.ID)
                    .ToList();

                OrderItemsList.ItemsSource = items;

                var payment = AppConnect.DentalCareBD.Payments
                    .FirstOrDefault(x => x.OrderID == selectedOrder.ID);

                if (payment != null)
                {
                    PaymentText.Text = "Способ оплаты: " + payment.PaymentMethods.Name;
                }
                else
                {
                    PaymentText.Text = "Способ оплаты: не выбран";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки состава заказа: " + ex.Message);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.framemain.Navigate(new CatalogPage());
        }
    }
}