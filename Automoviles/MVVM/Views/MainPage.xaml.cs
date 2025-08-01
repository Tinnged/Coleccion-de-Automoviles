using Automoviles.MVVM.ViewModels;

namespace Automoviles
{
    public partial class MainPage : ContentPage
    {
        AutomovilesViewModel viewModel = new AutomovilesViewModel();
        public MainPage()
        {
            InitializeComponent();
            this.BindingContext = viewModel;
        }
    }

}
