using System;
using System.Collections.Generic;

namespace POSNET.Domain.Entities;

public partial class TipoEstado
{
    public int Id { get; set; }

    public string? Nombre { get; set; }

    public virtual ICollection<Compra> Compras { get; set; } = new List<Compra>();
}
