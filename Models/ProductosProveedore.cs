using System;
using System.Collections.Generic;

namespace MVCCRUD.Models;

public partial class ProductosProveedore
{
    public int Id { get; set; }

    public int PedidoId { get; set; }

    public int ProductoId { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public virtual PedidosProveedore Pedido { get; set; } = null!;

    public virtual Producto Producto { get; set; } = null!;
}
