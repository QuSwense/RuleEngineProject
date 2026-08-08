using Microsoft.EntityFrameworkCore;
using RuleEngine.Data.Entities;

namespace RuleEngine.Data.Context;

public partial class RuleEngineDbContext : DbContext
{
    public RuleEngineDbContext()
    {
    }

    public RuleEngineDbContext(DbContextOptions<RuleEngineDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<EngineType> EngineTypes { get; set; }

    public virtual DbSet<ExecutionWorkflow> ExecutionWorkflows { get; set; }

    public virtual DbSet<Expression> Expressions { get; set; }

    public virtual DbSet<ExpressionCategory> ExpressionCategories { get; set; }

    public virtual DbSet<ExpressionDependency> ExpressionDependencies { get; set; }

    public virtual DbSet<ExpressionParameter> ExpressionParameters { get; set; }

    public virtual DbSet<ExpressionVersionHistory> ExpressionVersionHistories { get; set; }

    public virtual DbSet<GlobalConstant> GlobalConstants { get; set; }

    public virtual DbSet<OutputType> OutputTypes { get; set; }

    public virtual DbSet<RuleAssociation> RuleAssociations { get; set; }

    public virtual DbSet<SourceType> SourceTypes { get; set; }

    public virtual DbSet<WorkflowExpressionAssociation> WorkflowExpressionAssociations { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EngineType>(entity =>
        {
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ModifiedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<ExecutionWorkflow>(entity =>
        {
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ModifiedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<Expression>(entity =>
        {
            entity.HasIndex(e => e.Status, "IX_Expressions_Status").HasFilter("([IsDeleted]=(0))");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ModifiedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Status).HasDefaultValue("Active");
            entity.Property(e => e.Version).HasDefaultValue(1);

            entity.HasOne(d => d.Category).WithMany(p => p.Expressions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Expressions_ExpressionCategories");

            entity.HasOne(d => d.EngineType).WithMany(p => p.Expressions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Expressions_EngineTypes");

            entity.HasOne(d => d.OutputType).WithMany(p => p.Expressions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Expressions_OutputTypes");
        });

        modelBuilder.Entity<ExpressionCategory>(entity =>
        {
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ModifiedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<ExpressionDependency>(entity =>
        {
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ModifiedDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.DependsOnExpression).WithMany(p => p.ExpressionDependencyDependsOnExpressions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ExpressionDependencies_DependsOn");

            entity.HasOne(d => d.Expression).WithMany(p => p.ExpressionDependencyExpressions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ExpressionDependencies_Expression");
        });

        modelBuilder.Entity<ExpressionParameter>(entity =>
        {
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ModifiedDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Expression).WithMany(p => p.ExpressionParameters).HasConstraintName("FK_ExpressionParameters_Expressions");
        });

        modelBuilder.Entity<ExpressionVersionHistory>(entity =>
        {
            entity.HasOne(d => d.Expression).WithMany(p => p.ExpressionVersionHistories)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ExpressionVersionHistory_Expressions");
        });

        modelBuilder.Entity<GlobalConstant>(entity =>
        {
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ModifiedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<OutputType>(entity =>
        {
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ModifiedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<RuleAssociation>(entity =>
        {
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ModifiedDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Expression).WithMany(p => p.RuleAssociations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RuleAssociations_Expressions");
        });

        modelBuilder.Entity<SourceType>(entity =>
        {
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ModifiedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<WorkflowExpressionAssociation>(entity =>
        {
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ModifiedDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Expression).WithMany(p => p.WorkflowExpressionAssociations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WorkflowExpressionAssociations_Expression");

            entity.HasOne(d => d.Workflow).WithMany(p => p.WorkflowExpressionAssociations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WorkflowExpressionAssociations_Workflow");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
