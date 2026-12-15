
using System.Collections.ObjectModel;
using System.ComponentModel;
using TBD_RegistroBibliotecasDesconectado.Models.Entities;
using TBD_RegistroBibliotecasDesconectado.Repositories;

namespace TBD_RegistroBibliotecasDesconectado.ViewModels
{
    public class CatalogosViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private ObservableCollection<Libros> listaLibros = new();

        public ObservableCollection<Libros> ListaLibros
        {
            get { return listaLibros; }
            set { listaLibros = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ListaLibros))); }
        }

        LibrosRepository repos = new();

        public CatalogosViewModel()
        {
            Cargar();
        }

        public void Cargar()
        {
            ListaLibros = new ObservableCollection<Libros>(repos.GetAll());
        }
    }
}