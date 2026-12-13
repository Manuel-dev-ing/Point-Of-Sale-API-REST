using System;
using System.Collections.Generic;

namespace POSNET.API.Entidades;

public partial class ConfiguracionEmpresa
{
    public int Id { get; set; }

    public string NombreEmpresa { get; set; } = null!;

    public string? Direccion { get; set; }

    public string? Ciudad { get; set; }

    public string? Estado { get; set; }

    public string? CodigoPostal { get; set; }

    public string? Email { get; set; }

    public string? Telefono { get; set; }

    public string? SitioWeb { get; set; }

    public DateTime? ActualizadoEn { get; set; }
}
