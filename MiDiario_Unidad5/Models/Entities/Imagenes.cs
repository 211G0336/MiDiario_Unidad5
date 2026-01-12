using System;
using System.Collections.Generic;

namespace MiDiario_Unidad5.Models.Entities;

public partial class Imagenes
{
    public int Id { get; set; }

    public int IdNota { get; set; }

    public string Ruta { get; set; } = null!;

    public virtual Notas IdNotaNavigation { get; set; } = null!;
}
