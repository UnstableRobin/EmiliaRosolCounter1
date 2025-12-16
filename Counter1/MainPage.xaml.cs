namespace Counter1
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnButtonClicked1(object? sender, EventArgs e)
        {
            count++;

            Value.Text = count.ToString();
        }

        private void OnButtonClicked2(object? sender, EventArgs e)
        {
            count--;

            Value.Text = count.ToString();
        }
    }

}
