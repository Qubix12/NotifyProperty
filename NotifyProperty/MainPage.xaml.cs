using System.ComponentModel;

namespace NotifyProperty
{
    public partial class MainPage : ContentPage, INotifyPropertyChanged
    {
        private int _licznik = 0;

        public int Licznik
        {
            get => _licznik;
            set
            {
                if (_licznik != value)
                {
                    _licznik = value;
                    OnPropertyChanged(nameof(Licznik));
                }
            }
        }

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        private void OnPlusClicked(object sender, EventArgs e)
        {
            Licznik++;
        }

        private void OnMinusClicked(object sender, EventArgs e)
        {
            Licznik--;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
