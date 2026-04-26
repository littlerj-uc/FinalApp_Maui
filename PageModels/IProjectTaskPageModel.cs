using CommunityToolkit.Mvvm.Input;
using FinalAppV4.Models;

namespace FinalAppV4.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}