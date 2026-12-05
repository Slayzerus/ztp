using Microsoft.Extensions.DependencyInjection;

namespace ZTP_Lab1
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell())
            {
                Title = "ZTP Lab1 – przetwarzanie obrazu pod dotMemory",
                Width = 1440,
                Height = 960,
            };
        }
    }
}
