using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using TBD_RegistroBibliotecasDesconectado.Models.Entities;
using TBD_RegistroBibliotecasDesconectado.Repositories;

namespace TBD_RegistroBibliotecasDesconectado.ViewModels
{
    public class LibrosViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public ICommand NuevoLibroCommand { get; set; }
        public ICommand EditarCommand { get; set; }
        public ICommand EliminarCommand { get; set; }
        public Action<Libros?>? AbrirAgregar { get; set; }

        private string error = "";
        private Libros? libroSeleccionado;
        private ObservableCollection<Libros> listaLibros = new();

        public string Error
        {
            get { return error; }
            set { error = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Error))); }
        }

        public Libros? LibroSeleccionado
        {
            get { return libroSeleccionado; }
            set { libroSeleccionado = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LibroSeleccionado))); }
        }

        public ObservableCollection<Libros> ListaLibros
        {
            get { return listaLibros; }
            set { listaLibros = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ListaLibros))); }
        }

        LibrosRepository repos = new();

        public LibrosViewModel()
        {
            NuevoLibroCommand = new RelayCommand(NuevoLibro);
            EditarCommand = new RelayCommand(Editar);
            EliminarCommand = new RelayCommand(Eliminar);
            Cargar();
        }

        public void Cargar()
        {
            ListaLibros = new ObservableCollection<Libros>(repos.GetAll());
            LibroSeleccionado = null;
            Error = string.Empty;
        }

        public void NuevoLibro()
        {
            AbrirAgregar?.Invoke(null);
        }

        public void Editar()
        {
            if (LibroSeleccionado == null)
            {
                Error = "Selecciona un libro para editar";
                return;
            }

            AbrirAgregar?.Invoke(LibroSeleccionado);
        }

        public void Eliminar()
        {
            if (LibroSeleccionado == null)
            {
                Error = "Selecciona un libro para eliminar";
                return;
            }

            try
            {
                repos.Delete(LibroSeleccionado);
                Cargar();
            }
            catch (Exception ex)
            {
                Error = ex.Message;
            }
        }
    }
}