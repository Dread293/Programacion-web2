using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Practica01.Models;
namespace Practica01.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    public DbSet<BudgetLine>BudgetLines => Set<BudgetLine>();
    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Entity> Entities => Set<Entity>();
    public DbSet<ArticleEntity> ArticleEntities => Set<ArticleEntity>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Input> Inputs => Set<Input>();
    public DbSet<InputDetail> InputDetails => Set<InputDetail>();
    public DbSet<Balance> Balances => Set<Balance>();
    public DbSet<Person> People => Set<Person>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Output> Outputs => Set<Output>();
    public DbSet<OutputDetail> OutputDetails => Set<OutputDetail>();
    public DbSet<User> Users => Set<User>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<BudgetLine>(e =>
    {
        e.Property(p => p.DependsOf).HasColumnName("Depends_Of");

        e.HasOne(p => p.ParentBudgetLine)
         .WithMany(p => p.ChildBudgetLines)
         .HasForeignKey(p => p.DependsOf)
         .HasConstraintName("fk_budget_line_id_budget_line")
         .OnDelete(DeleteBehavior.NoAction);
    });

    modelBuilder.Entity<Article>(e =>
    {
        e.HasOne(p => p.BudgetLine)
         .WithMany(b => b.Articulos)
         .HasForeignKey(p => p.BudgetLineId)
         .HasConstraintName("fk_budget_line_id_Articles")
         .OnDelete(DeleteBehavior.NoAction);
    });

    modelBuilder.Entity<ArticleEntity>(e =>
    {
        e.HasOne(p => p.Article)
         .WithMany(a => a.ArticleEntities)
         .HasForeignKey(p => p.ArticleId)
         .HasConstraintName("fk_Articles_id_article_entities")
         .OnDelete(DeleteBehavior.NoAction);

        e.HasOne(p => p.Entity)
         .WithMany(en => en.ArticleEntities)
         .HasForeignKey(p => p.EntityId)
         .HasConstraintName("fk_Entities_id_article_entities")
         .OnDelete(DeleteBehavior.NoAction);
    });

    modelBuilder.Entity<Input>(e =>
    {
        e.HasOne(p => p.Supplier)
         .WithMany(s => s.Inputs)
         .HasForeignKey(p => p.SupplierId)
         .HasConstraintName("fk_suppliers_id_inputs")
         .OnDelete(DeleteBehavior.NoAction);

        e.HasOne(p => p.Entity)
         .WithMany(en => en.Inputs)
         .HasForeignKey(p => p.EntityId)
         .HasConstraintName("fk_Entities_id_inputs")
         .OnDelete(DeleteBehavior.NoAction);
    });

    modelBuilder.Entity<InputDetail>(e =>
    {
        e.HasOne(p => p.Input)
         .WithMany(i => i.InputDetails)
         .HasForeignKey(p => p.InputId)
         .HasConstraintName("fk_inputs_id_input_details")
         .OnDelete(DeleteBehavior.NoAction);

        e.HasOne(p => p.ArticleEntity)
         .WithMany(ae => ae.InputDetails)
         .HasForeignKey(p => p.ArticleEntitiesId)
         .HasConstraintName("fk_article_entities_id_input_details")
         .OnDelete(DeleteBehavior.NoAction);
    });

    modelBuilder.Entity<Balance>(e =>
    {
        e.HasOne(p => p.InputDetail)
         .WithOne(id => id.Balance)
         .HasForeignKey<Balance>(p => p.InputDetailId)
         .HasConstraintName("fk_input_details_id_balances")
         .OnDelete(DeleteBehavior.NoAction);
    });

    modelBuilder.Entity<Customer>(e =>
    {
        e.HasOne(p => p.Person)
         .WithOne(per => per.Customer)
         .HasForeignKey<Customer>(p => p.PersonId)
         .HasConstraintName("fk_people_id_customers")
         .OnDelete(DeleteBehavior.NoAction);
    });

    modelBuilder.Entity<Output>(e =>
    {
        e.HasOne(p => p.Customer)
         .WithMany(c => c.Outputs)
         .HasForeignKey(p => p.CustomerId)
         .HasConstraintName("fk_customers_id_outputs")
         .OnDelete(DeleteBehavior.NoAction);

        e.HasOne(p => p.Entity)
         .WithMany(en => en.Outputs)
         .HasForeignKey(p => p.EntityId)
         .HasConstraintName("fk_Entities_id_outputs")
         .OnDelete(DeleteBehavior.NoAction);
    });

    modelBuilder.Entity<OutputDetail>(e =>
    {
        e.HasOne(p => p.Output)
         .WithMany(o => o.OutputDetails)
         .HasForeignKey(p => p.OutputId)
         .HasConstraintName("fk_outputs_id_output_details")
         .OnDelete(DeleteBehavior.NoAction);

        e.HasOne(p => p.Balance)
         .WithMany(b => b.OutputDetails)
         .HasForeignKey(p => p.BalanceId)
         .HasConstraintName("fk_balances_id_output_details")
         .OnDelete(DeleteBehavior.NoAction);
    });

    modelBuilder.Entity<User>(e =>
    {
        e.HasOne(p => p.Entity)
         .WithMany(en => en.Users)
         .HasForeignKey(p => p.EntityId)
         .HasConstraintName("fk_Entities_id_users")
         .OnDelete(DeleteBehavior.NoAction);

        e.HasOne(p => p.Person)
         .WithOne(per => per.User)
         .HasForeignKey<User>(p => p.PersonId)
         .HasConstraintName("fk_people_id_users")
         .OnDelete(DeleteBehavior.NoAction);
    });
}
    
   


}