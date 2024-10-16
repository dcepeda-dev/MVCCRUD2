using System;
using System.Collections.Generic;

namespace MVCCRUD.Models;

public partial class Proveedore
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Contacto { get; set; }

    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public virtual ICollection<PedidosProveedore> PedidosProveedores { get; set; } = new List<PedidosProveedore>();

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
