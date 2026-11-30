using DTO;
using System.Windows;

namespace ShoeStoreWPF
{
    public partial class AddCustomerWindow : Window
    {
        public AddCustomerWindow()
        {
            InitializeComponent();
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            string firstName = FirstNameBox.Text.Trim();
            string lastName = LastNameBox.Text.Trim();
            string phone = PhoneBox.Text.Trim();
            string? address = string.IsNullOrWhiteSpace(AddressBox.Text) ? null : AddressBox.Text.Trim();

            if (firstName == "" || lastName == "" || phone == "")
            {
                ShowMessage("יש למלא שם פרטי, שם משפחה וטלפון", "חסרים פרטים", MessageBoxImage.Warning);
                return;
            }

            CustomerDTO customer = new CustomerDTO
            {
                FirstName = firstName,
                LastName = lastName,
                Phone = phone,
                CustomerAddress = address,
                MailingApproval = MailingApprovalBox.IsChecked ?? false
            };

            SaveButton.IsEnabled = false;
            try
            {
                bool added = await CustomerApi.AddAsync(customer);
                if (added)
                {
                    ShowMessage($"הלקוחה {firstName} {lastName} נוספה בהצלחה", "נשמר", MessageBoxImage.Information);
                    ClearForm();
                }
                else
                {
                    ShowMessage("השרת לא הוסיף את הלקוחה", "לא נשמר", MessageBoxImage.Warning);
                }
            }
            catch (HttpRequestException)
            {
                ShowMessage("אין חיבור לשרת. יש להפעיל את ShoeStoreWebAPI ולנסות שוב", "שגיאת חיבור", MessageBoxImage.Error);
            }
            finally
            {
                SaveButton.IsEnabled = true;
            }
        }

        private async void ShowList_Click(object sender, RoutedEventArgs e)
        {
            if (Owner is MainWindow mainWindow)
            {
                await mainWindow.LoadCustomersAsync();
                mainWindow.Activate();
            }
            else
            {
                new MainWindow().Show();
            }
            Close();
        }

        private void ClearForm()
        {
            FirstNameBox.Clear();
            LastNameBox.Clear();
            PhoneBox.Clear();
            AddressBox.Clear();
            MailingApprovalBox.IsChecked = false;
            FirstNameBox.Focus();
        }

        private static void ShowMessage(string text, string title, MessageBoxImage icon)
        {
            MessageBox.Show(text, title, MessageBoxButton.OK, icon, MessageBoxResult.OK,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
    }
}
