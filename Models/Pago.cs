using System;
using System.Collections.Generic;

namespace MVCCRUD.Models;

public partial class Pago
{
    public int Id { get; set; }

    public int FacturaId { get; set; }

    public decimal Monto { get; set; }

    public DateTime FechaPago { get; set; }

    public string MetodoPago { get; set; } = null!;

    public virtual Factura Factura { get; set; } = null!;
}
