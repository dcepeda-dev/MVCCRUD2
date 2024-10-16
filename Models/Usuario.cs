using System;
using System.Collections.Generic;

namespace MVCCRUD.Models;

public partial class Usuario
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Clave { get; set; } = null!;

    public bool Estado { get; set; }

    public DateTime FechaCreacion { get; set; }
}
