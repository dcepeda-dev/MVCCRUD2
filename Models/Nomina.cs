using System;
using System.Collections.Generic;

namespace MVCCRUD.Models;

public partial class Nomina
{
    public int Id { get; set; }

    public int EmpleadoId { get; set; }

    public DateTime FechaPago { get; set; }

    public decimal Monto { get; set; }

    public string? Descripcion { get; set; }

    public virtual Empleado Empleado { get; set; } = null!;
}
