using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RuleEngine.Data.Entities;

[Index("CategoryId", Name = "IX_Expressions_CategoryId")]
[Index("EngineTypeId", Name = "IX_Expressions_EngineTypeId")]
[Index("Name", Name = "UQ_Expressions_Name", IsUnique = true)]
[LinqToDB.Mapping.Table("Expressions")]
public partial class Expression : IEntity
{
    [Key]
    [LinqToDB.Mapping.Column]
    public int Id { get; set; }

    [StringLength(200)]
    [LinqToDB.Mapping.Column]
    public string Name { get; set; } = null!;

    [LinqToDB.Mapping.Column]
    public string? Description { get; set; }

    [LinqToDB.Mapping.Column]
    public string ExpressionText { get; set; } = null!;

    [LinqToDB.Mapping.Column]
    public int EngineTypeId { get; set; }

    [LinqToDB.Mapping.Column]
    public int OutputTypeId { get; set; }

    [LinqToDB.Mapping.Column]
    public int CategoryId { get; set; }

    [LinqToDB.Mapping.Column]
    public int Version { get; set; }

    [StringLength(20)]
    [LinqToDB.Mapping.Column]
    public string Status { get; set; } = null!;

    [LinqToDB.Mapping.Column]
    public bool IsDeleted { get; set; }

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

    [ForeignKey("CategoryId")]
    [InverseProperty("Expressions")]
    public virtual ExpressionCategory Category { get; set; } = null!;

    [ForeignKey("EngineTypeId")]
    [InverseProperty("Expressions")]
    public virtual EngineType EngineType { get; set; } = null!;

    [InverseProperty("DependsOnExpression")]
    public virtual ICollection<ExpressionDependency> ExpressionDependencyDependsOnExpressions { get; set; } = [];

    [InverseProperty("Expression")]
    public virtual ICollection<ExpressionDependency> ExpressionDependencyExpressions { get; set; } = [];

    [InverseProperty("Expression")]
    public virtual ICollection<ExpressionParameter> ExpressionParameters { get; set; } = [];

    [InverseProperty("Expression")]
    public virtual ICollection<ExpressionVersionHistory> ExpressionVersionHistories { get; set; } = [];

    [ForeignKey("OutputTypeId")]
    [InverseProperty("Expressions")]
    public virtual OutputType OutputType { get; set; } = null!;

    [InverseProperty("Expression")]
    public virtual ICollection<RuleAssociation> RuleAssociations { get; set; } = [];

    [InverseProperty("Expression")]
    public virtual ICollection<WorkflowExpressionAssociation> WorkflowExpressionAssociations { get; set; } = [];
}
