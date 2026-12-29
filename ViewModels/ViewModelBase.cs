using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace FactoryDesktop.ViewModels;

public abstract class ViewModelBase : ObservableObject
{
    public virtual Task LoadAsync() => Task.CompletedTask;
}
