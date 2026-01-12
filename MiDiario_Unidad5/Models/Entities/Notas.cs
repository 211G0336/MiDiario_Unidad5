using System;
using System.Collections.Generic;

namespace MiDiario_Unidad5.Models.Entities;

public partial class Notas
{
    public int Id { get; set; }

    public int Idusuario { get; set; }

    public string Contenido { get; set; } = null!;

    public string Titulo { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public virtual Usuarios IdusuarioNavigation { get; set; } = null!;

    public virtual ICollection<Imagenes> Imagenes { get; set; } = new List<Imagenes>();
}
