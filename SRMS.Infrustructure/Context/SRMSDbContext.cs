using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

using Microsoft.EntityFrameworkCore;
using SRMS.Data.Commons;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using SRMS.Data.Entities.ViewModels;
using SRMS.Data.Results;
using System.Linq.Expressions;


namespace SRMS.Infrustructure.Context;

public class SRMSDbContext : IdentityDbContext<User, Role, int, IdentityUserClaim<int>, IdentityUserRole<int>, IdentityUserLogin<int>, IdentityRoleClaim<int>, IdentityUserToken<int>>
{
  

    public SRMSDbContext(DbContextOptions<SRMSDbContext> options)
        : base(options)
    {
    }

    public DbSet<RolePermission> RolePermissions { get; set; }
    public virtual DbSet<User> UsersApplication { get; set; }
    public virtual DbSet<Role> RolesApp { get; set; }
    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<Admin> Admins { get; set; }

    public virtual DbSet<Attendance> Attendances { get; set; }

    public virtual DbSet<Bank> Banks { get; set; }

    public virtual DbSet<BonusEmployee> BonusEmployees { get; set; }

    public virtual DbSet<Cashier> Cashiers { get; set; }

    public virtual DbSet<Consum> Consums { get; set; }

    public virtual DbSet<CookingPatch> CookingPatches { get; set; }

    public virtual DbSet<Cost> Costs { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<DataRestaurant> DataRestaurants { get; set; }

    public virtual DbSet<Deduction> Deductions { get; set; }

    public virtual DbSet<DeliveryPerson> DeliveryPeople { get; set; }

    public virtual DbSet<DepartmentEmployee> DepartmentEmployees { get; set; }

    public virtual DbSet<DetailsJournal> DetailsJournals { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EmployeeMeal> EmployeeMeals { get; set; }

    public virtual DbSet<EmployeeShift> EmployeeShifts { get; set; }

    public virtual DbSet<RFIDTag> RFIDTags { get; set; }

    public virtual DbSet<Feedback> Feedbacks { get; set; }

    public virtual DbSet<FeedbackSource> FeedbackSources { get; set; }

    public virtual DbSet<Group> Groups { get; set; }

    public virtual DbSet<Ingredient> Ingredients { get; set; }

    public virtual DbSet<Inventory> Inventories { get; set; }

    public virtual DbSet<InventoryManager> InventoryManagers { get; set; }

    public virtual DbSet<JournalEntry> JournalEntries { get; set; }

    public virtual DbSet<Kitchen> Kitchens { get; set; }

    public virtual DbSet<KitchenDepartment> KitchenDepartments { get; set; }

    public virtual DbSet<Loan> Loans { get; set; }

    public virtual DbSet<LocationOrder> LocationOrders { get; set; }

    public virtual DbSet<MainInventory> MainInventories { get; set; }

    public virtual DbSet<Movement> Movements { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }
    public virtual DbSet<OtherEmployee> otherEmployees { get; set; }
    public virtual DbSet<Offer> Offers { get; set; }

    public virtual DbSet<OfferProductSize> OfferProductSizes { get; set; }

    public virtual DbSet<OrderMenu> OrderMenus { get; set; }

    public virtual DbSet<OrderPayVia> OrderPayVia { get; set; }

    public virtual DbSet<OrderProductsize> OrderProductsizes { get; set; }

    public virtual DbSet<Page> Pages { get; set; }

    //public virtual DbSet<PageHavePermission> PageHavePermissions { get; set; }

    public virtual DbSet<PartiesAddress> PartiesAddresses { get; set; }

    public virtual DbSet<PartiesPhone> PartiesPhones { get; set; }

    public virtual DbSet<Party> Parties { get; set; }

    public virtual DbSet<PaymentMethod> PaymentMethods { get; set; }

    //public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<PosCashier> PosCashiers { get; set; }

    public virtual DbSet<PosSale> PosSales { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductSize> ProductSizes { get; set; }

    public virtual DbSet<ProductionManager> ProductionManagers { get; set; }

    public virtual DbSet<Purchase> Purchases { get; set; }

    public virtual DbSet<PurchaseInvoice> PurchaseInvoices { get; set; }

    public virtual DbSet<RoleCreatGroupPage> RoleCreatGroupPages { get; set; }

    //public virtual DbSet<RolePermission> RolePermissions { get; set; }

    public virtual DbSet<SalaryDue> SalaryDues { get; set; }

    public virtual DbSet<Session> Sessions { get; set; }

    public virtual DbSet<Shift> Shifts { get; set; }

    public virtual DbSet<SubInventory> SubInventories { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<SystemSetting> SystemSettings { get; set; }

    public virtual DbSet<UnitOfMeasure> UnitOfMeasures { get; set; }

    //public  DbSet<vw_UserFullDetails> vw_UserFullDetails { get; set; }
    public DbSet<UserPartyDetails> UserPartyDetails { get; set; }
    public DbSet<PagePermission> PagePermissions { get; set; }
    public DbSet<UserRefreshToken> UserRefreshTokens { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        base.OnModelCreating(modelBuilder);

        //modelBuilder.Entity<RolePermission>(entity =>
        //{
        //    entity.HasKey(rp => new { rp.RoleId, rp.Permission });
        //    entity.HasOne<IdentityRole>()
        //    .WithMany()
        //    .HasForeignKey(rp => rp.RoleId)
        //    .IsRequired();
        //});
        modelBuilder.Entity<UserPartyDetails>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("v_UserPartyDetails", "dbo");
        });

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
           
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
               
                modelBuilder.Entity(entityType.ClrType)
                    .HasQueryFilter(ConvertFilterExpression(entityType.ClrType));
            }
        }
    }
    private static LambdaExpression ConvertFilterExpression(Type type)
    {
        var parameter = Expression.Parameter(type, "e");
        var property = Expression.Property(parameter, "IsDeleted");
        var falseConstant = Expression.Constant(false);
        var comparison = Expression.Equal(property, falseConstant);
        return Expression.Lambda(comparison, parameter);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
     
        var entries = ChangeTracker
            .Entries()
            .Where(e => e.Entity is BaseEntity && ( 
                    e.State == EntityState.Added
                    || e.State == EntityState.Modified));

        foreach (var entityEntry in entries)
        {
            var entity = (BaseEntity)entityEntry.Entity;

            if (entityEntry.State == EntityState.Added)
            {
                entity.CreatedAt = DateTime.UtcNow;
            }
            else if (entityEntry.State == EntityState.Modified)
            {
                entity.UpdatedAt = DateTime.UtcNow;
            }
        }

       
        return await base.SaveChangesAsync(cancellationToken);
    }

}