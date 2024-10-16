using System;
using System.Collections.Generic;

namespace MVCCRUD.Models;

public partial class Cuenta
{
    public int Id { get; set; }

    public string NombreCuenta { get; set; } = null!;

    public string TipoCuenta { get; set; } = null!;

    public decimal SaldoActual { get; set; }

    public virtual ICollection<Transaccione> Transacciones { get; set; } = new List<Transaccione>();
}
