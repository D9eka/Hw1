namespace Hw1
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnPhoneEntryTextChanged(object? sender, TextChangedEventArgs e)
        {
            Entry entry = (Entry)sender;
            entry.TextColor = entry.Text.Length == 11 ? Colors.Green : Colors.Red;
        }

        private void OnSendClicked(object? sender, EventArgs e)
        {
            string surname = SurnameEntry.Text;
            string name = NameEntry.Text;
            string patronymic = PatronymicEntry.Text;
            int age = int.Parse(AgeEntry.Text);
            string phone = PhoneEntry.Text;
            string? gender = MaleRadioBtn.IsChecked ? MaleRadioBtn.Content.ToString() : FemaleRadioBtn.Content.ToString();
            bool termsAccepted = TermsSwitch.IsToggled;

            string message = $"Фамилия: {surname}\n" +
                             $"Имя: {name}\n" +
                             $"Отчество: {patronymic}\n" +
                             $"Возраст: {age}\n" +
                             $"Телефон: {phone}\n" +
                             $"Пол: {gender}\n";

            DisplayAlert("Данные анкеты", message, "OK");
        }
    }
}
