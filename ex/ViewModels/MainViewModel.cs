using ex.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using NCalc;

namespace ex.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService databaseService;

        private double a;
        private double b;
        private double result;
        private string functionExpression = "x*x";
        public double A
        {
            get => a;
            set
            {
                a = value;
                OnPropertyChanged();
            }
        }

        public double B
        {
            get => b;
            set
            {
                b = value;
                OnPropertyChanged();
            }
        }

        public double Result
        {
            get => result;
            set
            {
                result = value;
                OnPropertyChanged();
            }
        }

        public string FunctionExpression
        {
            get => functionExpression;
            set
            {
                functionExpression = value;
                OnPropertyChanged();
            }
        }
        public RelayCommand CalculateCommand { get; }

        public MainViewModel()
        {
            databaseService = new DatabaseService();

            CalculateCommand =
                new RelayCommand(async _ => await CalculateAsync());
        }

        private async Task CalculateAsync()
        {

            Result = await Task.Run(() =>
            {
                int n = 1000000;

                double h = (B - A) / n;

                double sum = 0;

                object locker = new();

                Parallel.For(
                    1,
                    n,
                    () => 0.0,
                    (i, state, localSum) =>
                    {
                        double x = A + i * h;

                        localSum += Function(x);

                        return localSum;
                    },
                    localSum =>
                    {
                        lock (locker)
                        {
                            sum += localSum;
                        }
                    });

                return h * ((Function(A) + Function(B)) / 2 + sum);
            });
            databaseService.SaveResult(A, B, Result);
        }

        private double Function(double x)
        {
            try
            {
                Expression expression =
                    new Expression(FunctionExpression);

                expression.Parameters["x"] = x;

                return Convert.ToDouble(
                    expression.Evaluate());
            }
            catch
            {
                return 0;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

    }
}