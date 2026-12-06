using Microsoft.EntityFrameworkCore;
using BezanBebinApi.DAL.Model.BaseModels;
using BezanBebinApi.DAL.Model.SqlModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using BezanBebinApi.DAL.Model.SqlModels.StageModel;
using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;

namespace BezanBebinApi.DAL;

public class ApplicationDbContext : IdentityDbContext<AppUser, IdentityRole, string>
{

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<AppUser> AppUser { get; set; }
    public DbSet<UserOnline> UserOnline { get; set; }

    #region Global
    public DbSet<SmsLog> SmsLog { get; set; }
    public DbSet<EmailLog> EmailLog { get; set; }
    public DbSet<FileExplorer> FileExplorer { get; set; }
    public DbSet<Country> Country { get; set; }
    public DbSet<Slider> Slider { get; set; }
    #endregion

    #region Product
    public DbSet<Category> Category { get; set; }
    public DbSet<Stage> Stage { get; set; }
    #endregion



    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(BaseModelSql).Assembly);
        builder.AddRestrictDeleteBehaviorConvention();
        builder.AddSequentialGuidForIdConvention();
        builder.AddPluralizingTableNameConvention();
        builder.ApplySoftDeleteQueryFilters();

        #region User
        // for postgress sql
        /*builder.Entity<AppUser>(entity =>
		{
			entity.Property(x => x.Lat).HasColumnType("Precision(18,5)");
			entity.Property(x => x.Long).HasColumnType("Precision(18,5)");
		});*/

        builder.Entity<AppUser>()
        .HasOne(u => u.Country)
        .WithMany(c => c.UserCountryList)
        .HasForeignKey(u => u.CountryId);

        builder.Entity<AppUser>()
        .HasOne(u => u.State)
        .WithMany(c => c.UserStateList)
        .HasForeignKey(u => u.StateId);

        builder.Entity<AppUser>()
        .HasOne(u => u.Image)
        .WithMany(c => c.AppUserList)
        .HasForeignKey(u => u.FileId);
        #endregion

        #region Global
        builder.Entity<SmsLog>(entity => { entity.Property(e => e.Id).HasIdentityOptions(startValue: 2000); });
        builder.Entity<EmailLog>(entity => { entity.Property(e => e.Id).HasIdentityOptions(startValue: 2000); });

        #endregion

        #region Stage
        builder.Entity<Category>(entity => { entity.Property(e => e.Id).HasIdentityOptions(startValue: 1001); });
        /*builder.Entity<Category>()
		.HasOne(u => u.User)
		.WithMany(c => c.CategoryList)
		.HasForeignKey(u => u.CreatedBy);*/

        builder.Entity<Stage>(entity => { entity.Property(e => e.Id).HasIdentityOptions(startValue: 11542021); });
        builder.Entity<GameList>(entity => { entity.Property(e => e.Id).HasIdentityOptions(startValue: 1000); });
        builder.Entity<GameProfile>(entity => { entity.Property(e => e.Id).HasIdentityOptions(startValue: 1000); });
        builder.Entity<GameProfileStage>(entity => { entity.Property(e => e.Id).HasIdentityOptions(startValue: 1000); });
        #endregion
    }
}