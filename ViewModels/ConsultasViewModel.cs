using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using TBD_RegistroBibliotecasDesconectado.Models.Entities;
using TBD_RegistroBibliotecasDesconectado.Repositories;

namespace TBD_RegistroBibliotecasDesconectado.ViewModels
{
    public class ConsultasViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public ICommand FiltrarCommand { get; set; }
        public ICommand BuscarCommand { get; set; }

        private string error = "";
        private string texto = "";
        private bool porAutor;
        private Categorias? categoria;
        private ObservableCollection<Libros> listaLibros = new();
        private ObservableCollection<Categorias> listaCategorias = new();

        public string Error
        {
            get { return error; }
            set { error = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Error))); }
        }

        public string Texto
        {
            get { return texto; }
            set { texto = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Texto))); }
        }

        public bool PorAutor
        {
            get { return porAutor; }
            set { porAutor = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(PorAutor))); }
        }

        public Categorias? Categoria
        {
            get { return categoria; }
            set { categoria = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Categoria))); }
        }

        public ObservableCollection<Libros> ListaLibros
        {
            get { return listaLibros; }
            set { listaLibros = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ListaLibros))); }
        }

        public ObservableCollection<Categorias> ListaCategorias
        {
            get { return listaCategorias; }
            set { listaCategorias = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ListaCategorias))); }
        }

        LibrosRepository repos = new();

        public ConsultasViewModel()
        {
            FiltrarCommand = new RelayCommand(Filtrar);
            BuscarCommand = new RelayCommand(Buscar);
            Cargar();
        }

        public void Cargar()
        {
            ListaCategorias = new ObservableCollection<Categorias>(repos.GetCategorias());
            ListaLibros = new ObservableCollection<Libros>();
            Categoria = null;
            Texto = string.Empty;
            PorAutor = false;
            Error = string.Empty;
        }

        public void Filtrar()
        {
            if (Categoria == null)
            {
                Error = "Selecciona una categoría";
                return;
            }

            ListaLibros = new ObservableCollection<Libros>(repos.GetByCategoria(Categoria.IdCategoria));
            Error = ListaLibros.Count == 0 ? "No hay libros en esta categoría" : string.Empty;
        }

        public void Buscar()
        {
            if (string.IsNullOrWhiteSpace(Texto))
            {
                Error = "Escribe un título o autor para buscar";
                return;
            }

            string criterio = Texto.Trim();
            ListaLibros = new ObservableCollection<Libros>(PorAutor ? repos.GetByAutor(criterio) : repos.GetByTitulo(criterio));
            Error = ListaLibros.Count == 0 ? "No se encontraron libros" : string.Empty;
        }
    }
}