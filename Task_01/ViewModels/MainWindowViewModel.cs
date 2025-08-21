using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Task_01.Models;

namespace Task_01.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;


        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private int number1;
        public int Number1
        {
            get => number1;
            set
            {
                number1 = value;
                OnPropertyChanged();
            }
        }

        private int number2;
        public int Number2
        {
            get => number2;
            set
            {
                number2 = value;
                OnPropertyChanged();
            }
        }

        private int number3;
        public int Number3
        {
            get => number3;
            set
            {
                number3 = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddCommand { get; }

        private void OnAddCommandExecute(object? parameter)
        {
            Number3 = Ariph.Sum(Number1, Number2);
        }

        private bool CanAddCommandExecuted(object? parameter)
        {
            return Number1!=0 || Number2!=0;
        }

        public MainWindowViewModel()
        {
            AddCommand=new RelayCommand(OnAddCommandExecute, CanAddCommandExecuted);
        }
    }
}
