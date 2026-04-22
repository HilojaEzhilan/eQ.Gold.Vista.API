using eQ.Gold.Vista.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text;
namespace eQ.Gold.Vista.API.Data
{
    public class GoldVistaDbContext : DbContext
    {
        public GoldVistaDbContext(DbContextOptions<GoldVistaDbContext> options) : base(options)
        {
        }

        public DbSet<ProductGroup> ProductGroups { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Measurement> Measurements { get; set; }
        public DbSet<TaxGroup> TaxGroups { get; set; }
        public DbSet<Tax> Taxes { get; set; }
        public DbSet<TaxTemplate> TaxTemplates { get; set; }
        public DbSet<TaxTemplateMapping> TaxTemplateMappings { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<UserRoleMapping> UserRoleMappings { get; set; }
        public DbSet<Party> Parties { get; set; }
        public DbSet<PartyType> PartyTypes { get; set; }
        public DbSet<PartyBankDetail> PartyBankDetails { get; set; }
        public DbSet<PartyContactDetail> PartyContactDetails { get; set; }
        public DbSet<ImageDetail> ImageDetails { get; set; }
        public DbSet<Stock> Stock { get; set; }
        public DbSet<InwardHeader> InwardHeader { get; set; }
        public DbSet<InwardDetail> InwardDetail { get; set; }
        public DbSet<salesHeader> salesHeader { get; set; }
        public DbSet<salesDetail> salesDetail { get; set; }
        public DbSet<Branch> branches { get; set; }
        public DbSet<FinanceYear> FinanceYear { get; set; }
        public DbSet<OutwardHeader> OutwardHeader { get; set; }
        public DbSet<OutwardDetail> OutwardDetail { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Party>()
                .HasMany(p => p.PartyBankDetails)
                .WithOne(d => d.Party)
                .HasForeignKey(d => d.PartyId)
                .HasPrincipalKey(p => p.PartyId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Party>()
                .HasMany(p => p.PartyContactDetails)
                .WithOne(d => d.Party)
                .HasForeignKey(d => d.PartyId)
                .HasPrincipalKey(p => p.PartyId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Party>()
                 .HasMany(p => p.PartyContactDetails)
                 .WithOne(d => d.Party)
                 .HasForeignKey(d => d.PartyId)
                 .HasPrincipalKey(p => p.PartyId)
                 .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PartyBankDetail>()
                .HasQueryFilter(d => d.RefType == PartyBankDetail.PartyReferenceType);

            modelBuilder.Entity<PartyContactDetail>()
                .HasQueryFilter(d => d.RefType == PartyContactDetail.PartyReferenceType);

            modelBuilder.Entity<ImageDetail>()
             .Property(d => d.ImagePath)
             .HasColumnType("varbinary(max)")
             .HasConversion(
                 new ValueConverter<string?, byte[]?>(
                     v => string.IsNullOrWhiteSpace(v) ? null : Encoding.UTF8.GetBytes(v),
                     v => v == null ? null : Encoding.UTF8.GetString(v)));
        }
    }
}

