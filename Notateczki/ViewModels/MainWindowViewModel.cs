using System.Collections.ObjectModel;
using System.Windows.Input;
using Notateczki.Commands;
using Notateczki.Models;

namespace Notateczki.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private string _tytul = "";
        private string _tresc = "";

        private ObservableCollection<Notatki> _notatki;


        public ObservableCollection<Notatki> Notatki 
        {
            get => _notatki;
            set 
            {
                _notatki = value;
                onPropertyChanged();
            } 
        }

        public string Tytul
        {
            get { return _tytul; }
            set
            {
                _tytul = value;
                onPropertyChanged();
            }
        }

        public string Tresc
        {
            get { return _tresc; }
            set
            {
                _tresc = value;
                onPropertyChanged();
            }
        }

        public ICommand DodajCommand { get; }
        public ICommand UsunCommand { get; }

        public MainWindowViewModel()
        {
            Notatki = new ObservableCollection<Notatki>();

            DodajCommand = new RelayCommand(DodajNotatke, CzyDodac);
            UsunCommand = new RelayCommand(UsunNotatke);
        }

        private bool CzyDodac(object? parameter)
        {
            if (!string.IsNullOrWhiteSpace(Tytul) &&
                !string.IsNullOrWhiteSpace(Tresc))
            {
                return true;
            }

            return false;
        }

        private void DodajNotatke(object? parameter)
        {
            Notatki notatka = new Notatki();

            notatka.Tytul = Tytul;
            notatka.Tresc = Tresc;

            Notatki.Add(notatka);

            Tytul = "";
            Tresc = "";
        }

        private void UsunNotatke(object? parameter)
        {
            if (parameter is Notatki notatka)
            {
                Notatki.Remove(notatka); 
            }
        }
    }
}