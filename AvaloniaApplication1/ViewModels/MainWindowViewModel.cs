using System;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Threading.Tasks;
using ReactiveUI;

namespace AvaloniaApplication1.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    public MainWindowViewModel()
    {
        this.WhenAnyValue(x => x.Number)
            .Select(n => $"Number is {n}")
            .BindTo(this, x => x.Greeting);

        IncrementNumber = ReactiveCommand.Create<Unit>(_ =>
        {
            RxApp.MainThreadScheduler.Schedule(Number, (_, i) =>
            {
                Console.WriteLine($"Current Thread id: {Environment.CurrentManagedThreadId}");
                Number = i + 1;
                return Disposable.Empty;
            });
        });
        IncrementNumberBroken = ReactiveCommand.CreateFromTask<Unit>(async _ =>
        {
            await Task.Run(() => RxApp.MainThreadScheduler.Schedule(Number, (_, i) =>
            {
                Console.WriteLine($"Current Thread id: {Environment.CurrentManagedThreadId}");
                Number = i + 1;
                return Disposable.Empty;
            }));
        });
    }

    public ReactiveCommand<Unit, Unit> IncrementNumber { get; set; }
    public ReactiveCommand<Unit, Unit> IncrementNumberBroken { get; set; }

    private string _greeting = "";
    public string Greeting { get => _greeting;
        set => this.RaiseAndSetIfChanged(ref _greeting, value);
    }

    private int _number;
    public int Number { get => _number;
        set => this.RaiseAndSetIfChanged(ref _number, value);
    }
}
