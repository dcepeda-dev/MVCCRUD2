using System;
using System.Collections.Generic;

namespace MVCCRUD.Models;

public partial class Venta
{
    public int Id { get; set; }

    public int ClienteId { get; set; }

    public DateTime FechaVenta { get; set; }

    public decimal TotalVenta { get; set; }

    public string Estado { get; set; } = null!;

    public virtual Cliente Cliente { get; set; } = null!;
}
