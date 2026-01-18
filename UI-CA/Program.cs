using Microsoft.EntityFrameworkCore;
using SpaceSystem.BL;
using SpaceSystem.DAL;
using SpaceSystem.DAL.EF;
using SpaceSystem.UI.CA;

DbContextOptionsBuilder optionsBuilder = new DbContextOptionsBuilder();
optionsBuilder.UseSqlite("Data Source=../../../../space.db");
PlanetDbContext planetDbContext = new PlanetDbContext(optionsBuilder.Options);
if (planetDbContext.CreateDatabase(true))
{
    DataSeeder.Seed(planetDbContext);
}

IRepository repository = new EFRepository(planetDbContext);
IManager manager = new Manager(repository);
ConsoleUI ui = new ConsoleUI(manager);

ui.Run();