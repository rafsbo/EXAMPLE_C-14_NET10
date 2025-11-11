using MAUI_C14_NET10.Models;
using MAUI_C14_NET10.PageModels;

namespace MAUI_C14_NET10.Pages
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