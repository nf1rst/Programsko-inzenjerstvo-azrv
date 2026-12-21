using Microsoft.EntityFrameworkCore;
using prog_ing_azrv.Server.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.DAL
{
    public static class Db
    {
        public static AzrvContext Create()
        {
            var options = new DbContextOptionsBuilder<AzrvContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AzrvContext(options);
        }
        public static async Task SeedAsync(this AzrvContext context, params object[] entities)
        {
            context.AddRange(entities);
            await context.SaveChangesAsync();
            context.ChangeTracker.Clear();
        }
    }
}
