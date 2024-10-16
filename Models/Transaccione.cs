using System;
using System.Collections.Generic;

namespace MVCCRUD.Models;

public partial class Transaccione
{
    public int Id { get; set; }

    public int CuentaId { get; set; }

    public string TipoTransaccion { get; set; } = null!;

    public decimal Monto { get; set; }

    public DateTime FechaTransaccion { get; set; }

    public string? Descripcion { get; set; }

    public virtual Cuenta Cuenta { get; set; } = null!;
}
