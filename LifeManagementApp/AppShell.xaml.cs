using LifeManagementApp.Views;

namespace LifeManagementApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Pages that are NOT tabs must be registered as routes.
        // Then GoToAsync(nameof(AddTodoPage)) pushes it on top (with a back arrow).
        Routing.RegisterRoute(nameof(AddTodoPage), typeof(AddTodoPage));
    }
}
