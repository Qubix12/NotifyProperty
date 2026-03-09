using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace zadanie4
{
    public partial class MainPage : ContentPage, INotifyPropertyChanged
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        private double _waga;
        private double _wzrost;

        public double Waga
        {
            get => _waga;
            set
            {
                if (_waga != value)
                {
                    _waga = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(WynikBMI));
                    OnPropertyChanged(nameof(InterpretacjaBMI));
                }
            }
        }

        public double Wzrost
        {
            get => _wzrost;
            set
            {
                if (_wzrost != value)
                {
                    _wzrost = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(WynikBMI));
                    OnPropertyChanged(nameof(InterpretacjaBMI));
                }
            }
        }

        public double WynikBMI
        {
            get
            {
                if (_waga <= 0 || _wzrost <= 0) return 0;

                double wzrostWMetrach = _wzrost / 100;
                return _waga / (wzrostWMetrach * wzrostWMetrach);
            }
        }

        public string InterpretacjaBMI
        {
            get
            {
                if (WynikBMI == 0) return "Wprowadź poprawne dane";
                if (WynikBMI < 18.5) return "Niedowaga";
                if (WynikBMI < 25) return "Waga prawidłowa";
                if (WynikBMI < 30) return "Nadwaga";
                return "Otyłość";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
