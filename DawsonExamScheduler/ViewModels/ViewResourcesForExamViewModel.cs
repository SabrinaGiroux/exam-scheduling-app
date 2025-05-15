using ExamBooking.BusinessLogic;
using ReactiveUI;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Subjects;

namespace DawsonExamScheduler.ViewModels;

public class ViewResourcesForExamViewModel : ViewModelBase
{
    private List<Resource> _originalResources;
    public ObservableCollection<Resource> FilteredResources { get; }

    public ReactiveCommand<Unit, Unit> FilterByCategoryCommand { get; }
    public ReactiveCommand<Unit, Unit> SortByQuantityCommand { get; }
    public ReactiveCommand<Unit, Unit> SortByNameCommand { get; }
    public ReactiveCommand<Unit, Unit> ResetFiltersCommand { get; }
    public ReactiveCommand<Unit, Unit> BackCommand { get; }

    private readonly Subject<Unit> _backRequested = new();
    public IObservable<Unit> BackRequested => _backRequested;

    public string CategoryFilter { get; set; } = "";

    public ViewResourcesForExamViewModel(List<Resource> resources)
    {
        _originalResources = resources;
        FilteredResources = new ObservableCollection<Resource>(_originalResources);

        FilterByCategoryCommand = ReactiveCommand.Create(FilterByCategory);
        SortByQuantityCommand = ReactiveCommand.Create(SortByQuantity);
        SortByNameCommand = ReactiveCommand.Create(SortByName);
        ResetFiltersCommand = ReactiveCommand.Create(ResetFilters);
        BackCommand = ReactiveCommand.Create(() => _backRequested.OnNext(Unit.Default));
    }

    private void FilterByCategory()
    {
        var filtered = _originalResources
            .Where(r => r.Category.Contains(CategoryFilter, StringComparison.OrdinalIgnoreCase))
            .ToList();

        FilteredResources.Clear();
        foreach (var r in filtered)
            FilteredResources.Add(r);
    }

    private void SortByQuantity()
    {
        var sorted = FilteredResources.OrderByDescending(r => r.Quantity).ToList();
        FilteredResources.Clear();
        foreach (var r in sorted)
            FilteredResources.Add(r);
    }

    private void SortByName()
    {
        var sorted = FilteredResources.OrderBy(r => r.Name).ToList();
        FilteredResources.Clear();
        foreach (var r in sorted)
            FilteredResources.Add(r);
    }

    private void ResetFilters()
    {
        FilteredResources.Clear();
        foreach (var r in _originalResources)
            FilteredResources.Add(r);
    }
}
