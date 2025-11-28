using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebAPIMarket.Models;

public partial class DetalleVentum
{
    public int Id { get; set; }

    public int? VentaId { get; set; }

    public int? ProductoId { get; set; }

    public int? Cantidad { get; set; }

    public decimal? PrecioUnitario { get; set; }

    public virtual Producto? Producto { get; set; }


    [JsonIgnore]
    public virtual Venta? Venta { get; set; }
}
