using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RuleEngine.Data.Entities;

[Index("WorkflowId", "StepOrder", Name = "UQ_WorkflowStep", IsUnique = true)]
[LinqToDB.Mapping.Table("WorkflowExpressionAssociations")]
public partial class WorkflowExpressionAssociation : IEntity
{
    [Key]
    [LinqToDB.Mapping.Column]
    public int Id { get; set; }

    [LinqToDB.Mapping.Column]
    public int WorkflowId { get; set; }

    [LinqToDB.Mapping.Column]
    public int ExpressionId { get; set; }

    [LinqToDB.Mapping.Column]
    public int StepOrder { get; set; }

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
    [InverseProperty("WorkflowExpressionAssociations")]
    public virtual Expression Expression { get; set; } = null!;

    [ForeignKey("WorkflowId")]
    [InverseProperty("WorkflowExpressionAssociations")]
    public virtual ExecutionWorkflow Workflow { get; set; } = null!;
}
