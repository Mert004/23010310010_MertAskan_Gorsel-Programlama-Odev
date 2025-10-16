// BU SATIRI EKLEYİN
using MauiCalculator.Views;

namespace MauiCalculator
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Artık "using" satırını eklediğimiz için bu satır sorunsuz çalışacaktır.
            MainPage = new AppShell();
        }

        // Pencere boyutu için eklediğimiz kod
        protected override Window CreateWindow(IActivationState activationState)
        {
            var window = base.CreateWindow(activationState);
            window.Title = "Hesap Makinesi";
            const int newWidth = 420;
            const int newHeight = 700;
            window.Width = newWidth;
            window.Height = newHeight;
            return window;
        }
    }
}
