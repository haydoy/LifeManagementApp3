using LifeManagementApp.ViewModels;

namespace LifeManagementApp.Views;

public partial class AddTodoPage : ContentPage
{
    // A fresh ViewModel each time (registered as Transient) → the form is always empty.
    public AddTodoPage(AddTodoViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
using LifeManagementApp.ViewModels;

namespace LifeManagementApp.Views;

public partial class AddTodoPage : ContentPage
{
    // A fresh ViewModel each time (registered as Transient) → the form is always empty.
    public AddTodoPage(AddTodoViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
