using System;
using System.Collections.Generic;

namespace MiDiario_Unidad5.Models.Entities;

public partial class Usuarios
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string Contrasena { get; set; } = null!;

    public virtual ICollection<Notas> Notas { get; set; } = new List<Notas>();
}
