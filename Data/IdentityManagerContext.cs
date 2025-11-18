using IdentityManager_RA.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Data.Common;

namespace IdentityManager_RA.Data
{
    public class IdentityManagerContext: IdentityDbContext
    {
        public IdentityManagerContext(DbContextOptions options)
            :base(options)
        {
            
        }
        protected override void OnConfiguring(DbContextOptionsBuilder dbContextOptionsBuilder)
        {
            base.OnConfiguring(dbContextOptionsBuilder);
            dbContextOptionsBuilder.UseSqlite("Filename=IdentityManager.db");
            dbContextOptionsBuilder.AddInterceptors(new EnableForeignKeysInterceptor());
        }

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }

    }



    public class EnableForeignKeysInterceptor : DbCommandInterceptor
    {
        public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
            DbCommand command,
            CommandEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            command.CommandText = "PRAGMA foreign_keys = ON;" + command.CommandText;
            return base.NonQueryExecutingAsync(command, eventData, result, cancellationToken);
        }
    }
}
