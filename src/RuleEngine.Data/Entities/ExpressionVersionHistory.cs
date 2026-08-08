using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RuleEngine.Data.Entities;

[Index("ExpressionId", Name = "IX_ExpressionVersionHistory_ExpressionId")]
[LinqToDB.Mapping.Table("ExpressionVersionHistory")]
public partial class ExpressionVersionHistory : IEntity
{
    [Key]
    [LinqToDB.Mapping.Column]
    public int Id { get; set; }

    [LinqToDB.Mapping.Column]
    public int ExpressionId { get; set; }

    [LinqToDB.Mapping.Column]
    public int Version { get; set; }

    [LinqToDB.Mapping.Column]
    public string ExpressionText { get; set; } = null!;

    [LinqToDB.Mapping.Column]
    public DateTime ModifiedDate { get; set; }

    [StringLength(20)]
    [LinqToDB.Mapping.Column]
    public string ModifiedBy { get; set; } = null!;

    [ForeignKey("ExpressionId")]
    [InverseProperty("ExpressionVersionHistories")]
    public virtual Expression Expression { get; set; } = null!;
}
