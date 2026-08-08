using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace RuleEngine.Data.Entities;

[Index("Name", Name = "UQ_GlobalConstants_Name", IsUnique = true)]
[LinqToDB.Mapping.Table("GlobalConstants")]
public partial class GlobalConstant : IEntity
{
    [Key]
    [LinqToDB.Mapping.Column]
    public int Id { get; set; }

    [StringLength(100)]
    [LinqToDB.Mapping.Column]
    public string Name { get; set; } = null!;

    [LinqToDB.Mapping.Column]
    public string Value { get; set; } = null!;

    [StringLength(200)]
    [LinqToDB.Mapping.Column]
    public string DataType { get; set; } = null!;

    [StringLength(500)]
    [LinqToDB.Mapping.Column]
    public string? Description { get; set; }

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
}
