using System;
using System.Collections.Generic;

namespace TBD_RegistroBibliotecasDesconectado.Models.Entities;

public partial class Libros
{
    public int IdLibro { get; set; }

    public string Titulo { get; set; } = null!;

    public string Autor { get; set; } = null!;

    public string? Editorial { get; set; }

    public short? AnioPublicacion { get; set; }

    public string? Sinopsis { get; set; }

    public int IdCategoria { get; set; }

    public virtual Categorias IdCategoriaNavigation { get; set; } = null!;
}
