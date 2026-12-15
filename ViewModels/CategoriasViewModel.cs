using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using TBD_RegistroBibliotecasDesconectado.Models.Entities;
using TBD_RegistroBibliotecasDesconectado.Repositories;

namespace TBD_RegistroBibliotecasDesconectado.ViewModels
{
    public class CategoriasViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public ICommand NuevaCategoriaCommand { get; set; }
        public ICommand EditarCommand { get; set; }
        public ICommand EliminarCommand { get; set; }
        public Action<Categorias?>? AbrirAgregar { get; set; }

        private string error = "";
        private Categorias? categoriaSeleccionada;
        private ObservableCollection<Categorias> listaCategorias = new();

        public string Error
        {
            get { return error; }
            set { error = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Error))); }
        }

        public Categorias? CategoriaSeleccionada
        {
            get { return categoriaSeleccionada; }
            set { categoriaSeleccionada = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CategoriaSeleccionada))); }
        }

        public ObservableCollection<Categorias> ListaCategorias
        {
            get { return listaCategorias; }
            set { listaCategorias = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ListaCategorias))); }
        }

        LibrosRepository repos = new();

        public CategoriasViewModel()
        {
            NuevaCategoriaCommand = new RelayCommand(NuevaCategoria);
            EditarCommand = new RelayCommand(Editar);
            EliminarCommand = new RelayCommand(Eliminar);
            Cargar();
        }

        public void Cargar()
        {
            ListaCategorias = new ObservableCollection<Categorias>(repos.GetCategorias());
            CategoriaSeleccionada = null;
            Error = string.Empty;
        }

        public void NuevaCategoria()
        {
            AbrirAgregar?.Invoke(null);
        }

        public void Editar()
        {
            if (CategoriaSeleccionada == null)
            {
                Error = "Selecciona una categoría para editar";
                return;
            }

            AbrirAgregar?.Invoke(CategoriaSeleccionada);
        }

        public void Eliminar()
        {
            if (CategoriaSeleccionada == null)
            {
                Error = "Selecciona una categoría para eliminar";
                return;
            }

            try
            {
                int total = repos.GetTotalLibros(CategoriaSeleccionada.IdCategoria);
                if (total > 0)
                {
                    Error = $"No se puede eliminar: la categoría tiene {total} libro(s) asociado(s)";
                    return;
                }

                repos.DeleteCategoria(CategoriaSeleccionada);
                Cargar();
            }
            catch (Exception ex)
            {
                Error = ex.Message;
            }
        }
    }
}