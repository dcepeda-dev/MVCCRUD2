using System;
using System.Collections.Generic;

namespace MVCCRUD.Models;

public partial class Empleado
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public int CargoId { get; set; }

    public decimal Salario { get; set; }

    public int? DepartamentoId { get; set; }

    public virtual Cargo Cargo { get; set; } = null!;

    public virtual Departamento? Departamento { get; set; }

    public virtual ICollection<Nomina> Nominas { get; set; } = new List<Nomina>();
}
