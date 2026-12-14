using Api.ViewModels;

namespace Api.Views;

public partial class UniListPage : ContentPage
{
    public UniListPage(UniPageViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}