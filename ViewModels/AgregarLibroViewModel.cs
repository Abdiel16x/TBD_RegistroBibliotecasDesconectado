using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using TBD_RegistroBibliotecasDesconectado.Models.Entities;
using TBD_RegistroBibliotecasDesconectado.Repositories;

namespace TBD_RegistroBibliotecasDesconectado.ViewModels
{
    public class AgregarLibroViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public ICommand GuardarCommand { get; set; }
        public ICommand CancelarCommand { get; set; }

        private string error = "";
        private readonly Action volver;

        public Libros Libro { get; }
        public ObservableCollection<Categorias> ListaCategorias { get; }

        public string Error
        {
            get { return error; }
            set { error = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Error))); }
        }

        LibrosRepository repos = new();

        public AgregarLibroViewModel(Libros? libroEditar, Action volver)
        {
            this.volver = volver;
            ListaCategorias = new ObservableCollection<Categorias>(repos.GetCategorias());

            if (libroEditar == null)
            {
                Libro = new Libros();
            }
            else
            {
                Libro = new Libros
                {
                    IdLibro = libroEditar.IdLibro,
                    Titulo = libroEditar.Titulo,
                    Autor = libroEditar.Autor,
                    Editorial = libroEditar.Editorial,
                    AnioPublicacion = libroEditar.AnioPublicacion,
                    Sinopsis = libroEditar.Sinopsis,
                    IdCategoria = libroEditar.IdCategoria
                };
            }

            GuardarCommand = new RelayCommand(Guardar);
            CancelarCommand = new RelayCommand(Cancelar);
        }

        public void Guardar()
        {
            if (string.IsNullOrWhiteSpace(Libro.Titulo))
            {
                Error = "El título no puede estar vacío";
                return;
            }
            if (string.IsNullOrWhiteSpace(Libro.Autor))
            {
                Error = "Escriba el autor del libro";
                return;
            }
            if (Libro.IdCategoria == 0)
            {
                Error = "Selecciona una categoría";
                return;
            }
            if (Libro.AnioPublicacion == null || Libro.AnioPublicacion <= 0)
            {
                Error = "Escribe un año válido";
                return;
            }

            try
            {
                if (Libro.IdLibro == 0)
                {
                    repos.Insert(Libro);
                }
                else
                {
                    repos.Update(Libro);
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