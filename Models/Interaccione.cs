using System;
using System.Collections.Generic;

namespace MVCCRUD.Models;

public partial class Interaccione
{
    public int Id { get; set; }

    public int ClienteId { get; set; }

    public DateTime Fecha { get; set; }

    public string? Descripcion { get; set; }

    public string TipoInteraccion { get; set; } = null!;

    public virtual Cliente Cliente { get; set; } = null!;
}
