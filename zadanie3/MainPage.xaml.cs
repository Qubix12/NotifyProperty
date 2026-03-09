using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace zadanie3
{
    public partial class MainPage : ContentPage, INotifyPropertyChanged
    {

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
        }
        private string _tekst = string.Empty;
        private const int MaxLimit = 100;

        public string Tekst
        {
            get => _tekst;
            set
            {
                if (_tekst != value)
                {
                    _tekst = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(LiczbaZnakow));
                    OnPropertyChanged(nameof(PozostaloZnakow));
                    OnPropertyChanged(nameof(CzyPrzekroczono));
                }
            }
        }

        public int LiczbaZnakow => Tekst?.Length ?? 0;

        public int PozostaloZnakow => Math.Max(0, MaxLimit - LiczbaZnakow);

        public bool CzyPrzekroczono => LiczbaZnakow > MaxLimit;

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
