using CommunityToolkit.Mvvm.Input;
using System.ComponentModel;
using System.Windows.Input;
using TBD_RegistroBibliotecasDesconectado.Models.Entities;

namespace TBD_RegistroBibliotecasDesconectado.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private object? ventanaActual;

        public object? VentanaActual
        {
            get { return ventanaActual; }
            set { ventanaActual = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(VentanaActual))); }
        }

        public CatalogosViewModel CatalogoVM { get; set; }
        public LibrosViewModel LibrosVM { get; set; }
        public ConsultasViewModel ConsultasVM { get; set; }
        public CategoriasViewModel CategoriasVM { get; set; }
        public ICommand CambiarVentanaCommand { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void CambiarVentana(object? ventana)
        {
            if (ventana == CatalogoVM)
            {
                CatalogoVM.Cargar();
            }
            if (ventana == LibrosVM)
            {
                LibrosVM.Cargar();
            }
            if (ventana == ConsultasVM)
            {
                ConsultasVM.Cargar();
            }
            if (ventana == CategoriasVM)
            {
                CategoriasVM.Cargar();
            }

            VentanaActual = ventana;
        }

        private void AbrirAgregarLibro(Libros? libro)
        {
            VentanaActual = new AgregarLibroViewModel(libro, () => CambiarVentana(LibrosVM));
        }

        private void AbrirAgregarCategoria(Categorias? categoria)
        {
            VentanaActual = new AgregarCategoriaViewModel(categoria, () => CambiarVentana(CategoriasVM));
        }

        public MainViewModel()
        {
            CambiarVentanaCommand = new RelayCommand<object>(CambiarVentana);
            CatalogoVM = new CatalogosViewModel();
            LibrosVM = new LibrosViewModel();
            ConsultasVM = new ConsultasViewModel();
            CategoriasVM = new CategoriasViewModel();

            LibrosVM.AbrirAgregar = AbrirAgregarLibro;
            CategoriasVM.AbrirAgregar = AbrirAgregarCategoria;

            VentanaActual = LibrosVM;
        }
    }
}