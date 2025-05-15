using ExamBooking.BusinessLogic;
using ReactiveUI;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Subjects;
using ExamBooking.BusinessLogic.Helpers;

namespace DawsonExamScheduler.ViewModels;

public class FilteredResourceListViewModel : ViewModelBase
{
    public ObservableCollection<Resource> FilteredResources { get; }

    public ReactiveCommand<Unit, Unit> BackCommand { get; }
    public ReactiveCommand<string, Unit> FilterByTypeCommand { get; }
    public ReactiveCommand<string, Unit> FilterByCategoryCommand { get; }
    public ReactiveCommand<bool, Unit> FilterByAvailabilityCommand { get; }

    public ReactiveCommand<Unit, Unit> SortByNameCommand { get; }
    public ReactiveCommand<Unit, Unit> SortByQuantityCommand { get; }
    public ReactiveCommand<Unit, Unit> SortByExpiryCommand { get; }
    public ReactiveCommand<Unit, Unit> ShowAllCommand { get; }

    private readonly Subject<Unit> _backRequested = new();
    public IObservable<Unit> BackRequested => _backRequested;

    private readonly List<Resource> _allResources;

    public FilteredResourceListViewModel(List<Resource> allResources)
    {
        _allResources = allResources;
        FilteredResources = new ObservableCollection<Resource>(allResources);

        BackCommand = ReactiveCommand.Create(() => _backRequested.OnNext(Unit.Default));
        ShowAllCommand = ReactiveCommand.Create(ShowAll);

        FilterByTypeCommand = ReactiveCommand.Create<string>(type =>
        {
            SetList(SortingFilteringHelper.FilterResourcesByType(_allResources, type));
        });

        FilterByCategoryCommand = ReactiveCommand.Create<string>(category =>
        {
            SetList(SortingFilteringHelper.FilterResourcesByCategory(_allResources, category));
        });

        FilterByAvailabilityCommand = ReactiveCommand.Create<bool>(available =>
        {
            SetList(SortingFilteringHelper.FilterResourcesByAvailability(_allResources, available));
        });

        SortByNameCommand = ReactiveCommand.Create(() =>
        {
            SetList(SortingFilteringHelper.SortResourcesByName(FilteredResources.ToList()));
        });

        SortByQuantityCommand = ReactiveCommand.Create(() =>
        {
            SetList(SortingFilteringHelper.SortResourcesByQuantity(FilteredResources.ToList()));
        });

        SortByExpiryCommand = ReactiveCommand.Create(() =>
        {
            SetList(SortingFilteringHelper.SortResourcesByExpiry(FilteredResources.ToList()));
        });
    }

    private void SetList(List<Resource> list)
    {
        FilteredResources.Clear();
        foreach (var r in list)
            FilteredResources.Add(r);
    }

    private void ShowAll()
    {
        SetList(_allResources);
    }
}
