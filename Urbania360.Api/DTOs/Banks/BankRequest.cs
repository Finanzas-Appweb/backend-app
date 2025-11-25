using System.ComponentModel.DataAnnotations;

namespace Urbania360.Api.DTOs.Banks;

/// <summary>
/// Request para crear o actualizar un banco
/// </summary>
public class BankRequest
{
    [Required(ErrorMessage = "El nombre del banco es requerido")]
    [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
    public string Name { get; set; } = null!;

    /// <summary>
    /// Descripción del banco (opcional)
    /// </summary>
    [StringLength(200, ErrorMessage = "La descripción no puede exceder 200 caracteres")]
    public string? Description { get; set; }

    /// <summary>
    /// Tasa Efectiva Anual (TEA) - valor decimal (ej: 0.085 para 8.5%)
    /// </summary>
    [Required(ErrorMessage = "La tasa anual TEA es requerida")]
    [Range(0.0001, 0.5, ErrorMessage = "La tasa TEA debe estar entre 0.01% y 50%")]
    public decimal AnnualRateTea { get; set; }

    /// <summary>
    /// Tasa Nominal Anual (TNA) - valor decimal (ej: 0.0817 para 8.17%)
    /// </summary>
    [Required(ErrorMessage = "La tasa anual TNA es requerida")]
    [Range(0.0001, 0.5, ErrorMessage = "La tasa TNA debe estar entre 0.01% y 50%")]
    public decimal AnnualRateTna { get; set; }

    /// <summary>
    /// Fecha desde la cual es efectiva la tasa
    /// </summary>
    public DateTime? EffectiveFrom { get; set; }
}

/// <summary>
/// Response con datos de un banco
/// </summary>
public class BankResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal AnnualRateTea { get; set; }
    public decimal AnnualRateTna { get; set; }
    public DateTime? EffectiveFrom { get; set; }
}

/// <summary>
/// Resumen de banco para incluir en respuestas de simulación
/// </summary>
public class BankSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal AnnualRateTea { get; set; }
    public decimal AnnualRateTna { get; set; }
}
