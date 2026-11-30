using DTO;
using System.Windows;

namespace ShoeStoreWPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            StatusText.Text = "מתחבר לשרת...";
            for (int i = 0; i < 10; i++)
            {
                if (await LoadCustomersAsync())
                    return;

                await Task.Delay(1000);
            }
        }

        public async Task<bool> LoadCustomersAsync()
        {
            try
            {
                List<CustomerDTO> customers = await CustomerApi.GetAllAsync();
                CustomersGrid.ItemsSource = customers;
                StatusText.Text = $"סה\"כ {customers.Count} לקוחות";
                return true;
            }
            catch (HttpRequestException)
            {
                CustomersGrid.ItemsSource = null;
                StatusText.Text = "אין חיבור לשרת. יש להפעיל את ShoeStoreWebAPI וללחוץ על רענון";
                return false;
            }
        }

        private async void Refresh_Click(object sender, RoutedEventArgs e)
        {
            await LoadCustomersAsync();
        }

        private void AddCustomer_Click(object sender, RoutedEventArgs e)
        {
            AddCustomerWindow addWindow = new AddCustomerWindow();
            addWindow.Owner = this;
            addWindow.Show();
        }
    }
}
