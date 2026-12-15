using Microsoft.EntityFrameworkCore;
using TBD_RegistroBibliotecasDesconectado.Models.Data;
using TBD_RegistroBibliotecasDesconectado.Models.Entities;

namespace TBD_RegistroBibliotecasDesconectado.Repositories
{
    public class LibrosRepository
    {
        public IEnumerable<Libros> GetAll()
        {
            BibliotecaDescContext context = new();
            return context.Libros.Include(x => x.IdCategoriaNavigation).OrderBy(x => x.Titulo);
        }

        public IEnumerable<Libros> GetByTitulo(string titulo)
        {
            BibliotecaDescContext context = new();
            return context.Libros.Include(x => x.IdCategoriaNavigation).Where(x => x.Titulo.Contains(titulo)).OrderBy(x => x.Titulo);
        }

        public IEnumerable<Libros> GetByAutor(string autor)
        {
            BibliotecaDescContext context = new();
            return context.Libros.Include(x => x.IdCategoriaNavigation).Where(x => x.Autor.Contains(autor)).OrderBy(x => x.Titulo);
        }

        public IEnumerable<Libros> GetByCategoria(int idCategoria)
        {
            BibliotecaDescContext context = new();
            return context.Libros.Include(x => x.IdCategoriaNavigation).Where(x => x.IdCategoria == idCategoria).OrderBy(x => x.Titulo);
        }

        public void Insert(Libros libro)
        {
            BibliotecaDescContext context = new();
            context.Libros.Add(libro);
            context.SaveChanges();
        }

        public void Delete(Libros libro)
        {
            BibliotecaDescContext context = new();
            context.Libros.Remove(libro);
            context.SaveChanges();
        }

        public void Update(Libros libro)
        {
            BibliotecaDescContext context = new();
            Libros? entidad = context.Libros.FirstOrDefault(x => x.IdLibro == libro.IdLibro);

            if (entidad != null)
            {
                entidad.Titulo = libro.Titulo;
                entidad.Autor = libro.Autor;
                entidad.Editorial = libro.Editorial;
                entidad.AnioPublicacion = libro.AnioPublicacion;
                entidad.Sinopsis = libro.Sinopsis;
                entidad.IdCategoria = libro.IdCategoria;
                context.SaveChanges();
            }
        }

        public IEnumerable<Categorias> GetCategorias()
        {
            BibliotecaDescContext context = new();
            return context.Categorias.OrderBy(x => x.Nombre);
        }

        public int GetTotalLibros(int idCategoria)
        {
            BibliotecaDescContext context = new();
            return context.Libros.Count(x => x.IdCategoria == idCategoria);
        }

        public void InsertCategoria(Categorias categoria)
        {
            BibliotecaDescContext context = new();
            context.Categorias.Add(categoria);
            context.SaveChanges();
        }

        public void DeleteCategoria(Categorias categoria)
        {
            BibliotecaDescContext context = new();
            context.Categorias.Remove(categoria);
            context.SaveChanges();
        }

        public void UpdateCategoria(Categorias categoria)
        {
            BibliotecaDescContext context = new();
            Categorias? entidad = context.Categorias.FirstOrDefault(x => x.IdCategoria == categoria.IdCategoria);

            if (entidad != null)
            {
                entidad.Nombre = categoria.Nombre;
                entidad.Descripcion = categoria.Descripcion;
                context.SaveChanges();
            }
        }
    }
}