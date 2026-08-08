using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RuleEngine.Data.Entities;

[Index("Name", Name = "UQ_ExecutionWorkflows_Name", IsUnique = true)]
[LinqToDB.Mapping.Table("ExecutionWorkflows")]
public partial class ExecutionWorkflow : IEntity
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
    public string WorkflowDefinition { get; set; } = null!;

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

    [InverseProperty("Workflow")]
    public virtual ICollection<WorkflowExpressionAssociation> WorkflowExpressionAssociations { get; set; } = [];
}
