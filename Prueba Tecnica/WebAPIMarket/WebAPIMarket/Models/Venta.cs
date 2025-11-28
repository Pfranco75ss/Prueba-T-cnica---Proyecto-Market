using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebAPIMarket.Models;

public partial class Venta
{
    public int Id { get; set; }

    public DateTime? Fecha { get; set; }

    public int? ClienteId { get; set; }

    [JsonIgnore]
    public virtual Cliente? Cliente { get; set; }

    public virtual ICollection<DetalleVentum> DetalleVenta { get; set; } = new List<DetalleVentum>();
}
