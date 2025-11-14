namespace MauiApp4
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void GenerateTasks(object sender, EventArgs e)
        {
            List.Children.Clear();

            if (!int.TryParse(EntryCount.Text, out int count)) return;

            for (int i = 0; i < count; i++)
            {
                string text = (i % 2 == 0) ? $"Zadanie {i} – Priorytet wysoki" :
                    $"Zadanie {i} – Priorytet normalny";

                List.Children.Add(new Label { Text = text });
            }
        }
    }
}
