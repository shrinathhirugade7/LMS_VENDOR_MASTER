using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Helper.Data.Entities;

namespace Helper.Data
{
    public class DataDbContext : DbContext
    {
        public DataDbContext(DbContextOptions<DataDbContext> options)
            : base(options) { }

        // Add DbSets for tables
        public DbSet<Employee> Employees { get; set; }
        public DbSet<TLogin> TLogins { get; set; }
        public DbSet<OTP> TOTPs { get; set; }
        public DbSet<MAccess> MAccess { get; set; }
        public DbSet<MAccess> GetUserMenus { get; set; }  // For SP result
        public DbSet<MAccessObjRoleMap> MAccessObjRoleMaps { get; set; }
        public DbSet<MAccessPanel> MAccessPanels { get; set; }
        public DbSet<MAccessRole> MAccessRoles { get; set; }
        public DbSet<MAccessUsrRoleMap> MAccessUsrRoleMap { get; set; }
        public DbSet<MAuditTrail> AuditTrail { get; set; }
        public DbSet<TMailLog> MailLog { get; set; }
        public DbSet<MApprovalMatrix> ApprovalMatrix { get; set; }
        public DbSet<MMenuItems> MenuItems { get; set; }

        public DbSet<T_INVOICE_HDR> T_INVOICE_HDRs { get; set; }
        public DbSet<MVendor> MVendors { get; set; }
        public DbSet<TExportFileChecksum> ExportFileChecksum { get; set; }

    }
}

