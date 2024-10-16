using System;
using System.Collections.Generic;

namespace MVCCRUD.Models;

public partial class PedidosProveedore
{
    public int Id { get; set; }

    public int ProveedorId { get; set; }

    public DateTime FechaPedido { get; set; }

    public decimal TotalPedido { get; set; }

    public virtual ICollection<ProductosProveedore> ProductosProveedores { get; set; } = new List<ProductosProveedore>();

    public virtual Proveedore Proveedor { get; set; } = null!;
}
