using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RuleEngine.Data.Entities;

[Index("ExpressionId", Name = "IX_ExpressionParameters_ExpressionId")]
[LinqToDB.Mapping.Table("ExpressionParameters")]
public partial class ExpressionParameter : IEntity
{
    [Key]
    [LinqToDB.Mapping.Column]
    public int Id { get; set; }

    [LinqToDB.Mapping.Column]
    public int ExpressionId { get; set; }

    [StringLength(100)]
    [LinqToDB.Mapping.Column]
    public string ParameterName { get; set; } = null!;

    [StringLength(200)]
    [LinqToDB.Mapping.Column]
    public string DataType { get; set; } = null!;

    [LinqToDB.Mapping.Column]
    public string? DefaultValue { get; set; }

    [LinqToDB.Mapping.Column]
    public bool IsRequired { get; set; }

    [LinqToDB.Mapping.Column]
    public int SortOrder { get; set; }

    [LinqToDB.Mapping.Column]
    public DateTime CreatedDate { get; set; }

    [StringLength(20)]
    [LinqToDB.Mapping.Column]
    public string CreatedBy { get; set; } = null!;

    [LinqToDB.Mapping.Column]
    public DateTime ModifiedDate { get; set; }

    [StringLength(20)]
    [LinqToDB.Mapping.Column]
    public string ModifiedBy { get; set; } = null!;

    [ForeignKey("ExpressionId")]
    [InverseProperty("ExpressionParameters")]
    public virtual Expression Expression { get; set; } = null!;
}
