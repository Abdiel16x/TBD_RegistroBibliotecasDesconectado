using CommunityToolkit.Mvvm.Input;
using System.ComponentModel;
using System.Windows.Input;
using TBD_RegistroBibliotecasDesconectado.Models.Entities;
using TBD_RegistroBibliotecasDesconectado.Repositories;

namespace TBD_RegistroBibliotecasDesconectado.ViewModels
{
    public class AgregarCategoriaViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public ICommand GuardarCommand { get; set; }
        public ICommand CancelarCommand { get; set; }

        private string error = "";
        private readonly Action volver;

        public Categorias Categoria { get; }

        public string Error
        {
            get { return error; }
            set { error = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Error))); }
        }

        LibrosRepository repos = new();

        public AgregarCategoriaViewModel(Categorias? categoriaEditar, Action volver)
        {
            this.volver = volver;

            if (categoriaEditar == null)
            {
                Categoria = new Categorias();
            }
            else
            {
                Categoria = new Categorias
                {
                    IdCategoria = categoriaEditar.IdCategoria,
                    Nombre = categoriaEditar.Nombre,
                    Descripcion = categoriaEditar.Descripcion
                };
            }

            GuardarCommand = new RelayCommand(Guardar);
            CancelarCommand = new RelayCommand(Cancelar);
        }

        public void Guardar()
        {
            if (string.IsNullOrWhiteSpace(Categoria.Nombre))
            {
                Error = "El nombre no puede estar vacío";
                return;
            }

            try
            {
                if (Categoria.IdCategoria == 0)
                {
                    repos.InsertCategoria(Categoria);
                }
                else
                {
                    repos.UpdateCategoria(Categoria);
                }

                volver();
            }
            catch (Exception ex)
            {
                Error = ex.Message;
            }
        }

        public void Cancelar()
        {
            volver();
        }
    }
}