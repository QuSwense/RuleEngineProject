using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RuleEngine.Data.Entities;

[Index("Name", Name = "UQ_OutputTypes_Name", IsUnique = true)]
[LinqToDB.Mapping.Table("OutputTypes")]
public partial class OutputType : IEntity
{
    [Key]
    [LinqToDB.Mapping.Column]
    public int Id { get; set; }

    [StringLength(100)]
    [LinqToDB.Mapping.Column]
    public string Name { get; set; } = null!;

    [StringLength(500)]
    [LinqToDB.Mapping.Column]
    public string? Description { get; set; }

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

    [InverseProperty("OutputType")]
    public virtual ICollection<Expression> Expressions { get; set; } = [];
}
