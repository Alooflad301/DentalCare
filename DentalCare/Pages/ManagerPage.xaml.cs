using DentalCare.AppData;
using Microsoft.Win32;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
    /// Логика взаимодействия для ManagerPage.xaml
    /// </summary>
    public partial class ManagerPage : Page
    {
        private string currentTableName;

        public ManagerPage()
        {
            InitializeComponent();

            if (!CurrentUser.IsManager && !CurrentUser.IsAdmin)
            {
                MessageBox.Show("У вас нет доступа к панели менеджера!");
                AppFrame.framemain.Navigate(new CatalogPage());
                return;
            }

            AdminDeleteButton.Visibility = CurrentUser.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            TablesList.SelectedIndex = 0;
        }

        private Type GetEntityType(string tableName)
        {
            switch (tableName)
            {
                case "Patients": return typeof(Patients);
                case "Dentists": return typeof(Dentists);
                case "Specializations": return typeof(Specializations);
                case "DentistSpecializations": return typeof(DentistSpecializations);
                case "Services": return typeof(Services);
                case "Rooms": return typeof(Rooms);
                case "WorkSchedules": return typeof(WorkSchedules);
                case "AppointmentStatuses": return typeof(AppointmentStatuses);
                case "OrderStatuses": return typeof(OrderStatuses);
                case "Orders": return typeof(Orders);
                case "OrderItems": return typeof(OrderItems);
                case "Appointments": return typeof(Appointments);
                case "PaymentMethods": return typeof(PaymentMethods);
                case "Payments": return typeof(Payments);
                case "MedicalRecords": return typeof(MedicalRecords);
                case "Carts": return typeof(Carts);
                case "CartItems": return typeof(CartItems);
                default: return null;
            }
        }

        private void TablesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                var selectedItem = TablesList.SelectedItem as ListBoxItem;

                if (selectedItem == null)
                    return;

                currentTableName = selectedItem.Content.ToString();
                TableTitle.Text = "Таблица: " + currentTableName;

                LoadTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки таблицы: " + ex.Message);
            }
        }


        private void LoadTable()
        {
            try
            {
                Type entityType = GetEntityType(currentTableName);

                if (entityType == null)
                    return;

                var query = AppConnect.DentalCareBD.Set(entityType);

                System.Collections.IEnumerable records = (System.Collections.IEnumerable)query;
                var data = records.Cast<object>().ToList();

                ManagerDataGrid.ItemsSource = data;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки таблицы: " + ex.Message);
            }
        }


        private List<ForeignKeyItem> GetUserChoices()
        {
            return AppConnect.DentalCareBD.Users
                .Select(x => new ForeignKeyItem
                {
                    ID = x.ID,
                    Name = x.FullName
                }).ToList();
        }

        private List<ForeignKeyItem> GetPatientChoices()
        {
            return (from patient in AppConnect.DentalCareBD.Patients
                    join user in AppConnect.DentalCareBD.Users
                    on patient.UserID equals user.ID
                    select new ForeignKeyItem
                    {
                        ID = patient.ID,
                        Name = user.FullName
                    }).ToList();
        }

        private List<ForeignKeyItem> GetDentistChoices()
        {
            return AppConnect.DentalCareBD.Dentists
                .Select(x => new ForeignKeyItem
                {
                    ID = x.ID,
                    Name = x.FullName
                }).ToList();
        }

        private List<ForeignKeyItem> GetSpecializationChoices()
        {
            return AppConnect.DentalCareBD.Specializations
                .Select(x => new ForeignKeyItem
                {
                    ID = x.ID,
                    Name = x.Name
                }).ToList();
        }

        private List<ForeignKeyItem> GetServiceChoices()
        {
            return AppConnect.DentalCareBD.Services
                .Select(x => new ForeignKeyItem
                {
                    ID = x.ID,
                    Name = x.Name
                }).ToList();
        }

        private List<ForeignKeyItem> GetRoomChoices()
        {
            return AppConnect.DentalCareBD.Rooms
                .Select(x => new ForeignKeyItem
                {
                    ID = x.ID,
                    Name = x.RoomNumber.ToString()
                }).ToList();
        }

        private List<ForeignKeyItem> GetAppointmentStatusChoices()
        {
            return AppConnect.DentalCareBD.AppointmentStatuses
                .Select(x => new ForeignKeyItem
                {
                    ID = x.ID,
                    Name = x.Name
                }).ToList();
        }

        private List<ForeignKeyItem> GetOrderStatusChoices()
        {
            return AppConnect.DentalCareBD.OrderStatuses
                .Select(x => new ForeignKeyItem
                {
                    ID = x.ID,
                    Name = x.Name
                }).ToList();
        }

        private List<ForeignKeyItem> GetPaymentMethodChoices()
        {
            return AppConnect.DentalCareBD.PaymentMethods
                .Select(x => new ForeignKeyItem
                {
                    ID = x.ID,
                    Name = x.Name
                }).ToList();
        }

        private List<ForeignKeyItem> GetOrderChoices()
        {
            return AppConnect.DentalCareBD.Orders
                .Select(x => new ForeignKeyItem
                {
                    ID = x.ID,
                    Name = "Заказ №" + x.ID
                }).ToList();
        }

        private List<ForeignKeyItem> GetCartChoices()
        {
            return AppConnect.DentalCareBD.Carts
                .Select(x => new ForeignKeyItem
                {
                    ID = x.ID,
                    Name = "Корзина №" + x.ID
                }).ToList();
        }

        private List<ForeignKeyItem> GetOrderItemChoices()
        {
            return AppConnect.DentalCareBD.OrderItems
                .Select(x => new ForeignKeyItem
                {
                    ID = x.ID,
                    Name = "Позиция №" + x.ID + " — заказ №" + x.OrderID
                }).ToList();
        }

        private List<ForeignKeyItem> GetAppointmentChoices()
        {
            return AppConnect.DentalCareBD.Appointments
                .Select(x => new ForeignKeyItem
                {
                    ID = x.ID,
                    Name = "Приём №" + x.ID
                }).ToList();
        }

        private void ManagerDataGrid_AutoGeneratingColumn(
            object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            Type propertyType =
                Nullable.GetUnderlyingType(e.PropertyType) ?? e.PropertyType;

            if (e.PropertyName.EndsWith("ID"))
            {
                List<ForeignKeyItem> choices = null;

                switch (currentTableName + "." + e.PropertyName)
                {
                    case "Patients.UserID":
                        choices = GetUserChoices();
                        break;

                    case "Orders.PatientID":
                    case "Appointments.PatientID":
                    case "Carts.PatientID":
                    case "MedicalRecords.PatientID":
                        choices = GetPatientChoices();
                        break;

                    case "Orders.OrderStatusID":
                        choices = GetOrderStatusChoices();
                        break;

                    case "DentistSpecializations.DentistID":
                    case "WorkSchedules.DentistID":
                    case "Appointments.DentistID":
                    case "MedicalRecords.DentistID":
                        choices = GetDentistChoices();
                        break;

                    case "DentistSpecializations.SpecializationID":
                        choices = GetSpecializationChoices();
                        break;

                    case "OrderItems.ServiceID":
                    case "CartItems.ServiceID":
                        choices = GetServiceChoices();
                        break;

                    case "Appointments.RoomID":
                        choices = GetRoomChoices();
                        break;

                    case "Appointments.AppointmentStatusID":
                        choices = GetAppointmentStatusChoices();
                        break;

                    case "Payments.PaymentMethodID":
                        choices = GetPaymentMethodChoices();
                        break;

                    case "OrderItems.OrderID":
                    case "Payments.OrderID":
                        choices = GetOrderChoices();
                        break;

                    case "Appointments.OrderItemID":
                        choices = GetOrderItemChoices();
                        break;

                    case "MedicalRecords.AppointmentID":
                        choices = GetAppointmentChoices();
                        break;

                    case "CartItems.CartID":
                        choices = GetCartChoices();
                        break;
                }

                if (choices != null)
                {
                    e.Column = new DataGridComboBoxColumn
                    {
                        Header = e.PropertyName,
                        ItemsSource = choices,
                        DisplayMemberPath = "Name",
                        SelectedValuePath = "ID",
                        SelectedValueBinding = new Binding(e.PropertyName)
                        {
                            Mode = BindingMode.TwoWay,
                            UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
                        }
                    };

                    return;
                }
            }

            bool simpleType = propertyType.IsPrimitive ||
                              propertyType.IsEnum ||
                              propertyType == typeof(string) ||
                              propertyType == typeof(decimal) ||
                              propertyType == typeof(DateTime) ||
                              propertyType == typeof(TimeSpan) ||
                              propertyType == typeof(Guid);

            if (!simpleType)
            {
                e.Cancel = true;
                return;
            }

            if (e.PropertyName == "ID" || e.PropertyName == "PhotoPath")
                e.Column.IsReadOnly = true;

            if (propertyType == typeof(bool))
            {
                e.Column = new DataGridCheckBoxColumn
                {
                    Header = e.Column.Header,
                    Binding = new Binding(e.PropertyName)
                    {
                        Mode = BindingMode.TwoWay,
                        UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
                    },
                    IsReadOnly = e.Column.IsReadOnly
                };
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!CurrentUser.IsManager && !CurrentUser.IsAdmin)
                {
                    MessageBox.Show("Недостаточно прав!");
                    return;
                }

                if (string.IsNullOrEmpty(currentTableName))
                {
                    MessageBox.Show("Сначала выберите таблицу!");
                    return;
                }

                Type entityType = GetEntityType(currentTableName);

                if (entityType == null)
                {
                    MessageBox.Show("Не удалось определить тип записи!");
                    return;
                }

                object newEntity = Activator.CreateInstance(entityType);

                if (currentTableName == "Services")
                {
                    var service = (Services)newEntity;
                    service.Name = "Новая услуга";
                    service.Description = "";
                    service.Price = 1000;
                    service.DurationMinutes = 30;
                    service.IsActive = true;
                }

                AppConnect.DentalCareBD.Set(entityType).Add(newEntity);

                var items = ManagerDataGrid.ItemsSource == null
                    ? new List<object>()
                    : ManagerDataGrid.ItemsSource.Cast<object>().ToList();

                items.Add(newEntity);
                ManagerDataGrid.ItemsSource = items;

                ManagerDataGrid.SelectedItem = newEntity;
                ManagerDataGrid.ScrollIntoView(newEntity);

                MessageBox.Show(
                    "Новая запись добавлена. Заполните необходимые поля и нажмите «Сохранить изменения»."
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления записи: " + ex.Message);
            }
        }

        private void PhotoButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!CurrentUser.IsManager && !CurrentUser.IsAdmin)
                {
                    MessageBox.Show("Недостаточно прав!");
                    return;
                }

                if (currentTableName != "Services")
                {
                    MessageBox.Show("Выберите таблицу Services!");
                    return;
                }

                var selectedService = ManagerDataGrid.SelectedItem as Services;

                if (selectedService == null)
                {
                    MessageBox.Show("Сначала выберите услугу в таблице!");
                    return;
                }

                OpenFileDialog dialog = new OpenFileDialog
                {
                    Title = "Выберите фотографию услуги",
                    Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp"
                };

                if (dialog.ShowDialog() != true)
                    return;

                string imagesFolder = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "Images");

                if (!Directory.Exists(imagesFolder))
                    Directory.CreateDirectory(imagesFolder);

                string extension = System.IO.Path.GetExtension(dialog.FileName).ToLower();
                string fileName = Guid.NewGuid().ToString() + extension;

                string destinationPath = System.IO.Path.Combine(imagesFolder, fileName);

                File.Copy(dialog.FileName, destinationPath, true);

                selectedService.PhotoPath = "Images/" + fileName;

                MessageBox.Show(
                    "Фотография выбрана! Нажмите «Сохранить изменения», чтобы сохранить путь в базе данных."
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки фотографии: " + ex.Message);
            }
        }

        private bool ValidateServices()
        {
            AppConnect.DentalCareBD.Services.ToList();

            var changedServices = AppConnect.DentalCareBD.ChangeTracker
                .Entries<Services>()
                .Where(x => x.State == EntityState.Added || x.State == EntityState.Modified)
                .Select(x => x.Entity)
                .ToList();

            foreach (var service in changedServices)
            {
                if (string.IsNullOrWhiteSpace(service.Name))
                {
                    MessageBox.Show("Название услуги не может быть пустым!");
                    return false;
                }

                if (service.Price <= 0)
                {
                    MessageBox.Show("Цена услуги должна быть больше нуля!");
                    return false;
                }

                if (service.DurationMinutes <= 0)
                {
                    MessageBox.Show("Продолжительность услуги должна быть больше нуля!");
                    return false;
                }

                if (service.OldPrice.HasValue && service.OldPrice.Value <= service.Price)
                {
                    MessageBox.Show("Старая цена должна быть выше текущей!");
                    return false;
                }

                if (service.DiscountPercent.HasValue &&
                    (service.DiscountPercent.Value < 0 || service.DiscountPercent.Value > 100))
                {
                    MessageBox.Show("Скидка должна быть от 0 до 100 процентов!");
                    return false;
                }
            }

            return true;
        }

        private bool ValidateSystemDictionaries()
        {
            var appointmentNames = new[] { "Ожидает подтверждения", "Подтверждена", "Завершена", "Отменена" };
            var orderNames = new[] { "Новый", "В обработке", "Оплачен", "Завершён", "Отменён" };
            var paymentNames = new[] { "Наличные", "Банковская карта" };

            foreach (var entry in AppConnect.DentalCareBD.ChangeTracker.Entries<AppointmentStatuses>()
                .Where(x => x.State == EntityState.Modified))
            {
                string oldName = Convert.ToString(entry.OriginalValues["Name"]);
                if (appointmentNames.Contains(oldName) && oldName != entry.Entity.Name)
                {
                    MessageBox.Show("Нельзя переименовывать системные статусы приёмов!");
                    return false;
                }
            }

            foreach (var entry in AppConnect.DentalCareBD.ChangeTracker.Entries<OrderStatuses>()
                .Where(x => x.State == EntityState.Modified))
            {
                string oldName = Convert.ToString(entry.OriginalValues["Name"]);
                if (orderNames.Contains(oldName) && oldName != entry.Entity.Name)
                {
                    MessageBox.Show("Нельзя переименовывать системные статусы заказов!");
                    return false;
                }
            }

            foreach (var entry in AppConnect.DentalCareBD.ChangeTracker.Entries<PaymentMethods>()
                .Where(x => x.State == EntityState.Modified))
            {
                string oldName = Convert.ToString(entry.OriginalValues["Name"]);
                if (paymentNames.Contains(oldName) && oldName != entry.Entity.Name)
                {
                    MessageBox.Show("Нельзя переименовывать системные способы оплаты!");
                    return false;
                }
            }

            return true;
        }

        private bool ValidateOrderItems()
        {
            var changedItems = AppConnect.DentalCareBD.ChangeTracker
                .Entries<OrderItems>()
                .Where(x => x.State == EntityState.Added ||
                            x.State == EntityState.Modified)
                .Select(x => x.Entity)
                .ToList();

            if (changedItems.Count == 0)
                return true;

            AppConnect.DentalCareBD.Orders.ToList();
            AppConnect.DentalCareBD.Services.ToList();

            var orders = AppConnect.DentalCareBD.Orders.Local;
            var services = AppConnect.DentalCareBD.Services.Local;

            foreach (var item in changedItems)
            {
                if (item.Quantity <= 0)
                {
                    MessageBox.Show("Количество услуги в заказе должно быть больше нуля!");
                    return false;
                }

                if (item.UnitPrice <= 0)
                {
                    MessageBox.Show("Стоимость услуги в заказе должна быть больше нуля!");
                    return false;
                }

                if (!orders.Any(x => x.ID == item.OrderID))
                {
                    MessageBox.Show("Выбранный заказ не существует!");
                    return false;
                }

                if (!services.Any(x => x.ID == item.ServiceID))
                {
                    MessageBox.Show("Выбранная услуга не существует!");
                    return false;
                }
            }

            return true;
        }

        private bool ValidateWorkSchedules()
        {
            var changedSchedules = AppConnect.DentalCareBD.ChangeTracker
                .Entries<WorkSchedules>()
                .Where(x => x.State == EntityState.Added || x.State == EntityState.Modified)
                .Select(x => x.Entity)
                .ToList();

            if (changedSchedules.Count == 0)
                return true;

            AppConnect.DentalCareBD.Dentists.ToList();
            AppConnect.DentalCareBD.WorkSchedules.ToList();

            var allSchedules = AppConnect.DentalCareBD.WorkSchedules.Local.ToList();
            var dentists = AppConnect.DentalCareBD.Dentists.Local.ToList();

            foreach (var schedule in changedSchedules)
            {
                int day = schedule.DayOfWeek;

                if (day < 1 || day > 7)
                {
                    MessageBox.Show("День недели должен быть числом от 1 до 7: 1 — понедельник, 7 — воскресенье!");
                    return false;
                }

                if (schedule.StartTime < TimeSpan.Zero || schedule.EndTime > TimeSpan.FromDays(1) ||
                    schedule.StartTime >= schedule.EndTime)
                {
                    MessageBox.Show("Укажите корректное время: окончание должно быть позже начала в пределах одного дня!");
                    return false;
                }

                var dentist = dentists.FirstOrDefault(x => x.ID == schedule.DentistID);

                if (dentist == null)
                {
                    MessageBox.Show("Выбранный врач не существует!");
                    return false;
                }

                if (schedule.IsActive && !dentist.IsActive)
                {
                    MessageBox.Show("Нельзя назначить активное расписание неактивному врачу!");
                    return false;
                }

                if (!schedule.IsActive)
                    continue;

                foreach (var other in allSchedules)
                {
                    if (ReferenceEquals(schedule, other) || !other.IsActive ||
                        other.DentistID != schedule.DentistID || other.DayOfWeek != schedule.DayOfWeek)
                        continue;

                    if (schedule.StartTime < other.EndTime && schedule.EndTime > other.StartTime)
                    {
                        MessageBox.Show("У этого врача уже существует пересекающееся рабочее расписание на выбранный день!");
                        return false;
                    }
                }
            }

            return true;
        }

        private bool ValidateAppointments()
        {
            var changedAppointments = AppConnect.DentalCareBD.ChangeTracker
                .Entries<Appointments>()
                .Where(x => x.State == EntityState.Added || x.State == EntityState.Modified)
                .Select(x => x.Entity)
                .ToList();

            if (changedAppointments.Count == 0)
                return true;

            AppConnect.DentalCareBD.Appointments.ToList();
            AppConnect.DentalCareBD.OrderItems.ToList();
            AppConnect.DentalCareBD.Orders.ToList();
            AppConnect.DentalCareBD.AppointmentStatuses.ToList();
            AppConnect.DentalCareBD.WorkSchedules.ToList();
            AppConnect.DentalCareBD.Dentists.ToList();
            AppConnect.DentalCareBD.Rooms.ToList();
            AppConnect.DentalCareBD.Patients.ToList();

            var allAppointments = AppConnect.DentalCareBD.Appointments.Local.ToList();
            var orderItems = AppConnect.DentalCareBD.OrderItems.Local.ToList();
            var orders = AppConnect.DentalCareBD.Orders.Local.ToList();
            var statuses = AppConnect.DentalCareBD.AppointmentStatuses.Local.ToList();
            var schedules = AppConnect.DentalCareBD.WorkSchedules.Local.ToList();
            var dentists = AppConnect.DentalCareBD.Dentists.Local.ToList();
            var rooms = AppConnect.DentalCareBD.Rooms.Local.ToList();
            var patients = AppConnect.DentalCareBD.Patients.Local.ToList();

            foreach (var appointment in changedAppointments)
            {
                if (appointment.EndAt <= appointment.StartAt ||
                    appointment.EndAt.Date != appointment.StartAt.Date)
                {
                    MessageBox.Show("Время окончания приёма должно быть позже начала, приём не должен переходить на следующие сутки!");
                    return false;
                }

                var orderItem = orderItems.FirstOrDefault(x => x.ID == appointment.OrderItemID);
                if (orderItem == null)
                {
                    MessageBox.Show("Выбранная позиция заказа не существует!");
                    return false;
                }

                var order = orders.FirstOrDefault(x => x.ID == orderItem.OrderID);
                if (order == null || order.PatientID != appointment.PatientID)
                {
                    MessageBox.Show("Пациент приёма должен совпадать с пациентом, которому принадлежит заказ!");
                    return false;
                }

                if (!patients.Any(x => x.ID == appointment.PatientID))
                {
                    MessageBox.Show("Выбранный пациент не существует!");
                    return false;
                }

                var dentist = dentists.FirstOrDefault(x => x.ID == appointment.DentistID);
                if (dentist == null || !dentist.IsActive)
                {
                    MessageBox.Show("Для приёма необходимо выбрать существующего активного врача!");
                    return false;
                }

                var room = rooms.FirstOrDefault(x => x.ID == appointment.RoomID);
                if (room == null || !room.IsActive)
                {
                    MessageBox.Show("Для приёма необходимо выбрать существующий активный кабинет!");
                    return false;
                }

                var status = statuses.FirstOrDefault(x => x.ID == appointment.AppointmentStatusID);
                if (status == null)
                {
                    MessageBox.Show("Выберите существующий статус приёма!");
                    return false;
                }

                if (status.Name == "Завершена")
                {
                    if (appointment.EndAt > DateTime.Now)
                    {
                        MessageBox.Show("Нельзя отметить приём завершённым до времени его окончания!");
                        return false;
                    }
                    continue;
                }

                if (status.Name == "Отменена")
                    continue;

                if (appointment.StartAt <= DateTime.Now)
                {
                    MessageBox.Show("Активный приём должен быть назначен на будущую дату и время!");
                    return false;
                }

                int day = ((int)appointment.StartAt.DayOfWeek + 6) % 7 + 1;
                TimeSpan appointmentStart = appointment.StartAt.TimeOfDay;
                TimeSpan appointmentEnd = appointment.EndAt.TimeOfDay;

                bool hasSchedule = schedules.Any(schedule =>
                    schedule.IsActive && schedule.DentistID == appointment.DentistID &&
                    schedule.DayOfWeek == day && appointmentStart >= schedule.StartTime &&
                    appointmentEnd <= schedule.EndTime);

                if (!hasSchedule)
                {
                    MessageBox.Show("Приём назначен вне рабочего расписания врача или у врача нет рабочего расписания на этот день!");
                    return false;
                }

                foreach (var other in allAppointments)
                {
                    if (ReferenceEquals(appointment, other))
                        continue;

                    var otherStatus = statuses.FirstOrDefault(x => x.ID == other.AppointmentStatusID);
                    if (otherStatus == null || otherStatus.Name == "Отменена")
                        continue;

                    if (other.OrderItemID == appointment.OrderItemID)
                    {
                        MessageBox.Show("Для этой позиции заказа уже создан приём!");
                        return false;
                    }

                    bool timeOverlap = appointment.StartAt < other.EndAt && appointment.EndAt > other.StartAt;
                    if (!timeOverlap)
                        continue;

                    if (appointment.DentistID == other.DentistID)
                    {
                        MessageBox.Show("Нельзя назначить врача на два приёма одновременно!");
                        return false;
                    }

                    if (appointment.RoomID == other.RoomID)
                    {
                        MessageBox.Show("В выбранное время кабинет уже занят!");
                        return false;
                    }

                    if (appointment.PatientID == other.PatientID)
                    {
                        MessageBox.Show("У пациента уже есть другой приём в это время!");
                        return false;
                    }
                }
            }

            return true;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!CurrentUser.IsManager && !CurrentUser.IsAdmin)
                {
                    MessageBox.Show("Недостаточно прав!");
                    return;
                }

                ManagerDataGrid.CommitEdit(DataGridEditingUnit.Cell, true);
                ManagerDataGrid.CommitEdit(DataGridEditingUnit.Row, true);

                if (!ValidateServices())
                    return;

                if (!ValidateSystemDictionaries())
                    return;

                if (!ValidateOrderItems())
                    return;

                if (!ValidateWorkSchedules())
                    return;

                if (!ValidateAppointments())
                    return;

                AppConnect.DentalCareBD.SaveChanges();

                MessageBox.Show("Изменения успешно сохранены!");

                LoadTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось сохранить изменения. Проверьте заполнение полей и связи между таблицами.\n\n"
                    + ex.Message
                );
            }
        }

        private void AdminDeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!CurrentUser.IsAdmin)
                {
                    MessageBox.Show("Удалять записи может только администратор!");
                    return;
                }

                if (string.IsNullOrEmpty(currentTableName))
                {
                    MessageBox.Show("Сначала выберите таблицу!");
                    return;
                }

                var selected = ManagerDataGrid.SelectedItem;
                if (selected == null)
                {
                    MessageBox.Show("Выберите запись для удаления!");
                    return;
                }

                if (currentTableName == "Services")
                {
                    var service = selected as Services;
                    if (service != null && AppConnect.DentalCareBD.OrderItems.Any(x => x.ServiceID == service.ID))
                    {
                        MessageBox.Show("Невозможно удалить товар, так как он присутствует в одном или нескольких заказах.");
                        return;
                    }
                    if (service != null && AppConnect.DentalCareBD.CartItems.Any(x => x.ServiceID == service.ID))
                    {
                        MessageBox.Show("Невозможно удалить услугу, так как она находится в корзине одного или нескольких пациентов.");
                        return;
                    }
                }

                var result = MessageBox.Show("Удалить выбранную запись из таблицы " + currentTableName + "?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result != MessageBoxResult.Yes)
                    return;

                Type entityType = GetEntityType(currentTableName);
                AppConnect.DentalCareBD.Set(entityType).Remove(selected);
                AppConnect.DentalCareBD.SaveChanges();

                MessageBox.Show("Запись успешно удалена!");
                LoadTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить запись. Возможно, она связана с другими данными. Сначала проверьте связанные записи.\n\n" + ex.Message);
                if (ManagerDataGrid.SelectedItem != null)
                {
                    var entry = AppConnect.DentalCareBD.Entry(ManagerDataGrid.SelectedItem);
                    if (entry.State == EntityState.Deleted)
                        entry.State = EntityState.Unchanged;
                }
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.framemain.Navigate(new CatalogPage());
        }
    }
}