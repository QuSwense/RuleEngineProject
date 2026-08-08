using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RuleEngine.Data.Entities;

[Index("ExpressionId", "DependsOnExpressionId", Name = "UQ_ExpressionDependency", IsUnique = true)]
[LinqToDB.Mapping.Table("ExpressionDependencies")]
public partial class ExpressionDependency : IEntity
{
    [Key]
    [LinqToDB.Mapping.Column]
    public int Id { get; set; }

    [LinqToDB.Mapping.Column]
    public int ExpressionId { get; set; }

    [LinqToDB.Mapping.Column]
    public int DependsOnExpressionId { get; set; }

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

    [ForeignKey("DependsOnExpressionId")]
    [InverseProperty("ExpressionDependencyDependsOnExpressions")]
    public virtual Expression DependsOnExpression { get; set; } = null!;

    [ForeignKey("ExpressionId")]
    [InverseProperty("ExpressionDependencyExpressions")]
    public virtual Expression Expression { get; set; } = null!;
}
