using FinalAppV4.Models;
using FinalAppV4.PageModels;

namespace FinalAppV4.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}