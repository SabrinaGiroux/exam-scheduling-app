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

        private Resource? _selectedResource;
        public Resource? SelectedResource
        {
            get => _selectedResource;
            set => this.RaiseAndSetIfChanged(ref _selectedResource, value);
        }

        public ReactiveCommand<Unit, Unit> UpdateCommand { get; }
        public ReactiveCommand<Unit, Unit> BackCommand { get; }

        private readonly ResourceManager _resourceManager;

        private readonly Subject<Unit> _backRequested = new();
        public IObservable<Unit> BackRequested => _backRequested;

        public DateTimeOffset? SelectedExpiryDate
        {
            get => SelectedResource?.ExpiryDate;
            set
            {
                if (SelectedResource != null && value.HasValue)
                {
                    SelectedResource.ExpiryDate = value.Value.DateTime;
                }
            }
        }
        public string QuantityText
        {
            get => SelectedResource?.Quantity.ToString() ?? "";
            set
            {
                if (SelectedResource != null && int.TryParse(value, out var parsed))
                {
                    SelectedResource.Quantity = parsed;
                }
            }
        }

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
            try
            {
                if (SelectedResource == null) return;

                Console.WriteLine($"Updating resource: {SelectedResource.Name}, Qty = {SelectedResource.Quantity}");
                _resourceManager.UpdateResource(SelectedResource);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Update failed: " + ex.Message);
            }
        }
    }
}
