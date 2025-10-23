using System.Text.RegularExpressions;
using Domain.AIChat;
using Domain.AppConfigs;
using Domain.AppHistories;
using Domain.Departments;
using Domain.DomainSearchs;
using Domain.DomainCheckDailys;
using Domain.Facebooks;
using Domain.GreetingCards;
using Domain.Identity.RoleClaims;
using Domain.Identity.Roles;
using Domain.Identity.UserClaim;
using Domain.Identity.UserLogins;
using Domain.Identity.UserRoles;
using Domain.Identity.Users;
using Domain.Identity.UserTokens;
using Domain.IssuingAgencys;
using Domain.KeywordRankings;
using Domain.PicDomainAssignments;
using Domain.Positions;
using Domain;

using Domain.UserDepartments;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Domain.Brands;
using Domain.GroupKeywords;
using Domain.Mainsites;
using Domain.TelegramBots;
using Domain.FootballSchedules;
using Domain.Leagues;
using Domain.SeoKpiWeights;
using Domain.Keywords;
using Domain.CpdDailies;
using Domain.CpdChanges;
using Domain.Task9.SeoDailyDatas;

namespace SqlServ4r.EntityFramework
{
    public class DreamContext
        : IdentityDbContext<User, Role, int, UserClaim, UserRole, UserLogin, RoleClaim, UserToken>
    {
        public DbSet<AppHistory> AppHistories { get; set; }
        public DbSet<Position> Positions { get; set; }

        public DbSet<Department> Departments { get; set; }

        public DbSet<UserDepartment> UserDepartments { get; set; }

        public DbSet<IssuingAgency> IssuingAgencies { get; set; }
        public DbSet<League> Leagues { get; set; }
       
        public DbSet<AppConfig> AppConfigs { get; set; }
        public DbSet<GreetingCard> GreetingCards { get; set; }
        public DbSet<KeywordRanking> KeywordRankings { get; set; }
        public DbSet<PicDomainAssignment> PicDomainAssignments { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<GroupKeyword> GroupKeywords { get; set; }
        public DbSet<Domain.Groups.Group> Groups { get; set; }
        public DbSet<Mainsite> Mainsites { get; set; }
        public DbSet<TelegramContentGroup> TelegramContentGroups { get; set; }
        public DbSet<FootballSchedule> FootballSchedules { get; set; }
        public DbSet<FacebookGroup> FacebookGroups { get; set; }
        public DbSet<FacebookComment> FacebookComments { get; set; }
        public DbSet<AIChat> AIChats { get; set; }
        public DbSet<DomainSearch> DomainSearches { get; set; }
        public DbSet<DomainCheckDaily> DomainCheckDailies { get; set; }
        public DbSet<SeoKpiWeight> SeoKpiWeights { get; set; }
        public DbSet<Keyword> Keywords { get; set; }
        public DbSet<KeywordMonthlyMetric> KeywordMonthlyMetrics { get; set; }
        public DbSet<UserKeywordSelection> UserKeywordSelections { get; set; }
        public DbSet<CpdDaily> CpdDailies { get; set; }
        public DbSet<CpdChange> CpdChanges { get; set; }
        public DbSet<SeoDailyData> SeoDailyDatas { get; set; }

        public DreamContext(DbContextOptions<DreamContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                var tableName = entityType.GetTableName();
                if (!string.IsNullOrEmpty(tableName) && tableName.StartsWith("AspNet"))
                {
                    entityType.SetTableName(tableName.Substring(6));
                }
            }

            builder.Entity<FacebookComment>()
            .HasIndex(c => c.FacebookUrl)
            .IsUnique();

            builder.Entity<FacebookGroup>()
                .HasIndex(g => g.GroupUrl)
                .IsUnique();

            builder.Entity<Mainsite>(entity =>
            {
                entity.HasKey(p => p.Id);
            });
            builder.Entity<League>(entity =>
            {
                entity.HasKey(p => p.Id);
            });

            builder.Entity<TelegramContentGroup>(entity =>
            {
                entity.HasKey(p => p.Id);
            });

            builder.Entity<Brand>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.HasMany(p => p.Groups)
                    .WithOne(g => g.Brand)
                    .HasForeignKey(g => g.BrandId);
            });

builder.Entity<Domain.Groups.Group>(entity =>
{
    entity.HasKey(p => p.Id);
    entity.HasOne(g => g.Brand)
        .WithMany(b => b.Groups)
        .HasForeignKey(g => g.BrandId);
});

builder.Entity<GroupKeyword>(entity =>
{
    entity.HasKey(p => p.Id);
    entity.HasOne(gk => gk.Group)
        .WithMany(g => g.GroupKeywords)
        .HasForeignKey(gk => gk.GroupId);
});
            builder.Entity<KeywordRanking>(entity =>
            {
                entity.HasKey(p => p.Id);
            });

            builder.Entity<PicDomainAssignment>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.HasIndex(p => new { p.PicName, p.Domain }).IsUnique();
            });

            // Keywords
            builder.Entity<Keyword>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.ToTable("keywords");
                entity.HasIndex(p => new { p.BrandId, p.KeywordText }).IsUnique();
            });

            builder.Entity<KeywordMonthlyMetric>(entity =>
            {
                entity.ToTable("keyword_monthly_metrics");
                entity.HasKey(p => new { p.KeywordId, p.YearMonth });
            });

            builder.Entity<UserKeywordSelection>(entity =>
            {
                entity.ToTable("user_keyword_selections");
                entity.HasKey(p => p.Id);
                entity.HasIndex(p => new { p.UserId, p.KeywordId }).IsUnique();
                entity.HasIndex(p => new { p.UserId, p.IsActive }).HasDatabaseName("IX_UKS_User_Active");
                entity.HasIndex(p => p.KeywordId).HasDatabaseName("IX_UKS_Keyword");
            });

            builder
                .Entity<AppHistory>()
                .HasOne<User>(x => x.User)
                .WithMany(x => x.AppHistoryUsers)
                .HasForeignKey(x => x.UserId);

            //relative 1-n : position  - user
            builder
                .Entity<User>()
                .HasOne<Position>(x => x.Position)
                .WithMany(x => x.Users)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            builder
                .Entity<UserDepartment>()
                .HasKey(sc => new
                {
                    sc.Id,
                    sc.DepartmentId,
                    sc.UserId
                });
            builder
                .Entity<UserDepartment>()
                .HasOne<User>(x => x.User)
                .WithMany(x => x.UserDepartments)
                .HasForeignKey(x => x.UserId);

            builder
                .Entity<UserDepartment>()
                .HasOne<Department>(x => x.Department)
                .WithMany(x => x.UserDepartments)
                .HasForeignKey(x => x.DepartmentId);

            builder
                .Entity<FootballSchedule>()
                .HasKey(p => p.Id);

            builder
                .Entity<DomainSearch>()
                .HasKey(p => p.Id);

            builder
                .Entity<SeoKpiWeight>(entity =>
                {
                    entity.HasKey(p => p.Id);
                    entity.ToTable("seo_kpi_weights");
                    entity.HasIndex(p => new { p.Level, p.Ranking }).IsUnique();
                });

            // CPD Daily configuration
            builder.Entity<CpdDaily>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.ToTable("cpd_daily");
                entity.HasIndex(x => new { x.DateKey, x.BusinessKeyHash }).IsUnique().HasDatabaseName("uq_day_key");
                entity.HasIndex(x => x.DateKey).HasDatabaseName("idx_date");
                entity.HasIndex(x => x.Pic).HasDatabaseName("idx_pic");
                entity.HasIndex(x => x.Brand).HasDatabaseName("idx_brand");
            });

            // CPD Changes configuration
            builder.Entity<CpdChange>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.ToTable("cpd_changes");
                entity.HasIndex(x => x.DateKey).HasDatabaseName("idx_day");
                entity.HasIndex(x => x.BusinessKeyHash).HasDatabaseName("idx_bkey");
            });

            // SEO Daily Data configuration
            builder.Entity<SeoDailyData>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.ToTable("seo_daily_datas", "qcadmin");
                entity.HasIndex(x => x.DataDate).HasDatabaseName("idx_data_date");
                entity.HasIndex(x => x.Keyword).HasDatabaseName("idx_keyword");
                entity.HasIndex(x => x.Team).HasDatabaseName("idx_team");
                entity.HasIndex(x => new { x.DataDate, x.Team }).HasDatabaseName("idx_data_date_team");
                entity.HasIndex(x => x.BrandId).HasDatabaseName("idx_brand_id");
                
                // Configure relationship with Brand
                entity.HasOne(x => x.Brand)
                    .WithMany()
                    .HasForeignKey(x => x.BrandId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }

        public static void SetUniqueForProperties(ModelBuilder builder)
        {
            builder.Entity<Role>(entity =>
            {
                entity.HasIndex(p => p.Name).IsUnique(true);
                entity.HasIndex(p => p.Code).IsUnique(true);
            });

            builder.Entity<User>(entity =>
            {
                entity.HasIndex(p => p.PhoneNumber).IsUnique(true);
                entity.HasIndex(p => p.UserCode).IsUnique(true);
                entity.HasIndex(p => p.Email).IsUnique(true);
            });


            builder.Entity<Position>(entity =>
            {
                entity.HasIndex(p => p.Name).IsUnique(true);
                entity.HasIndex(p => p.Code).IsUnique(true);
            });

            builder.Entity<Department>(entity =>
            {
                entity.HasIndex(p => p.Name).IsUnique(true);
                entity.HasIndex(p => p.Code).IsUnique(true);
            });

            builder.Entity<IssuingAgency>(entity =>
            {
                entity.HasIndex(p => p.Name).IsUnique(true);
                entity.HasIndex(p => p.Code).IsUnique(true);
            });
        }
    }
}
