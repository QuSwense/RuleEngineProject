using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RuleEngine.Data.Entities;

[Index("EntityType", "EntityId", Name = "IX_RuleAssociations_Entity")]
[LinqToDB.Mapping.Table("RuleAssociations")]
public partial class RuleAssociation : IEntity
{
    [Key]
    [LinqToDB.Mapping.Column]
    public int Id { get; set; }

    [LinqToDB.Mapping.Column]
    public int ExpressionId { get; set; }

    [StringLength(200)]
    [LinqToDB.Mapping.Column]
    public string EntityType { get; set; } = null!;

    [StringLength(200)]
    [LinqToDB.Mapping.Column]
    public string EntityId { get; set; } = null!;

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

    [ForeignKey("ExpressionId")]
    [InverseProperty("RuleAssociations")]
    public virtual Expression Expression { get; set; } = null!;
}
