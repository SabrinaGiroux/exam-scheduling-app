using ExamBooking.BusinessLogic;
using ReactiveUI;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Subjects;

namespace DawsonExamScheduler.ViewModels
{

    public class UpdateResourceViewModel : ViewModelBase
    {
        public ObservableCollection<Resource> AllResources { get; }
        public Resource? SelectedResource { get; set; }

        public ReactiveCommand<Unit, Unit> UpdateCommand { get; }
        public ReactiveCommand<Unit, Unit> BackCommand { get; }

        private readonly ResourceManager _resourceManager;

        private readonly Subject<Unit> _backRequested = new();
        public IObservable<Unit> BackRequested => _backRequested;

        public UpdateResourceViewModel(List<Resource> resources, ResourceManager manager)
        {
            _resourceManager = manager;

            AllResources = new ObservableCollection<Resource>(resources);
            SelectedResource = AllResources.FirstOrDefault();

            UpdateCommand = ReactiveCommand.Create(UpdateResource);
            BackCommand = ReactiveCommand.Create(() => _backRequested.OnNext(Unit.Default));
        }

        private void UpdateResource()
        {
            if (SelectedResource == null)
                return;

            _resourceManager.UpdateResource(SelectedResource);
        }
    }
}
