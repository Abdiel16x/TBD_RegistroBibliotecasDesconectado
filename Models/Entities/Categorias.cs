using System;
using System.Collections.Generic;

namespace TBD_RegistroBibliotecasDesconectado.Models.Entities;

public partial class Categorias
{
    public int IdCategoria { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<Libros> Libros { get; set; } = new List<Libros>();
}
