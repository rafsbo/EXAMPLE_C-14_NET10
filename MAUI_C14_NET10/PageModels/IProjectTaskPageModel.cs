using CommunityToolkit.Mvvm.Input;
using MAUI_C14_NET10.Models;

namespace MAUI_C14_NET10.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}