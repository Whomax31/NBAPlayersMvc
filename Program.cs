using Microsoft.EntityFrameworkCore;
using NBAPlayersMvc.Data;
using NBAPlayersMvc.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=NBAPlayers.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    context.Database.Migrate();

    if (!context.Teams.Any())
    {
        context.Teams.AddRange(
            new Team { Name = "Atlanta Hawks" },
            new Team { Name = "Boston Celtics" },
            new Team { Name = "Brooklyn Nets" },
            new Team { Name = "Charlotte Hornets" },
            new Team { Name = "Chicago Bulls" },
            new Team { Name = "Cleveland Cavaliers" },
            new Team { Name = "Dallas Mavericks" },
            new Team { Name = "Denver Nuggets" },
            new Team { Name = "Detroit Pistons" },
            new Team { Name = "Golden State Warriors" },
            new Team { Name = "Houston Rockets" },
            new Team { Name = "Indiana Pacers" },
            new Team { Name = "Los Angeles Clippers" },
            new Team { Name = "Los Angeles Lakers" },
            new Team { Name = "Memphis Grizzlies" },
            new Team { Name = "Miami Heat" },
            new Team { Name = "Milwaukee Bucks" },
            new Team { Name = "Minnesota Timberwolves" },
            new Team { Name = "New Orleans Pelicans" },
            new Team { Name = "New York Knicks" },
            new Team { Name = "Oklahoma City Thunder" },
            new Team { Name = "Orlando Magic" },
            new Team { Name = "Philadelphia 76ers" },
            new Team { Name = "Phoenix Suns" },
            new Team { Name = "Portland Trail Blazers" },
            new Team { Name = "Sacramento Kings" },
            new Team { Name = "San Antonio Spurs" },
            new Team { Name = "Toronto Raptors" },
            new Team { Name = "Utah Jazz" },
            new Team { Name = "Washington Wizards" }
        );

        context.SaveChanges();
    }

    if (!context.Positions.Any())
    {
        context.Positions.AddRange(
            new Position { Name = "PG" },
            new Position { Name = "SG" },
            new Position { Name = "SF" },
            new Position { Name = "PF" },
            new Position { Name = "C" }
        );

        context.SaveChanges();
    }

    if (!context.Players.Any())
    {
        var teams = context.Teams.ToDictionary(t => t.Name, t => t.Id);
        var positions = context.Positions.ToDictionary(p => p.Name, p => p.Id);

        context.Players.AddRange(
            new Player { Name = "Trae Young", Age = 26, TeamId = teams["Atlanta Hawks"], PositionId = positions["PG"] },
            new Player { Name = "Jayson Tatum", Age = 27, TeamId = teams["Boston Celtics"], PositionId = positions["SF"] },
            new Player { Name = "Mikal Bridges", Age = 28, TeamId = teams["Brooklyn Nets"], PositionId = positions["SF"] },
            new Player { Name = "LaMelo Ball", Age = 23, TeamId = teams["Charlotte Hornets"], PositionId = positions["PG"] },
            new Player { Name = "Zach LaVine", Age = 30, TeamId = teams["Chicago Bulls"], PositionId = positions["SG"] },
            new Player { Name = "Donovan Mitchell", Age = 28, TeamId = teams["Cleveland Cavaliers"], PositionId = positions["SG"] },
            new Player { Name = "Luka Doncic", Age = 26, TeamId = teams["Dallas Mavericks"], PositionId = positions["PG"] },
            new Player { Name = "Nikola Jokic", Age = 30, TeamId = teams["Denver Nuggets"], PositionId = positions["C"] },
            new Player { Name = "Cade Cunningham", Age = 23, TeamId = teams["Detroit Pistons"], PositionId = positions["PG"] },
            new Player { Name = "Stephen Curry", Age = 37, TeamId = teams["Golden State Warriors"], PositionId = positions["PG"] },
            new Player { Name = "Jalen Green", Age = 23, TeamId = teams["Houston Rockets"], PositionId = positions["SG"] },
            new Player { Name = "Tyrese Haliburton", Age = 25, TeamId = teams["Indiana Pacers"], PositionId = positions["PG"] },
            new Player { Name = "Kawhi Leonard", Age = 34, TeamId = teams["Los Angeles Clippers"], PositionId = positions["SF"] },
            new Player { Name = "LeBron James", Age = 40, TeamId = teams["Los Angeles Lakers"], PositionId = positions["SF"] },
            new Player { Name = "Anthony Davis", Age = 32, TeamId = teams["Los Angeles Lakers"], PositionId = positions["C"] },
            new Player { Name = "Ja Morant", Age = 25, TeamId = teams["Memphis Grizzlies"], PositionId = positions["PG"] },
            new Player { Name = "Jimmy Butler", Age = 35, TeamId = teams["Miami Heat"], PositionId = positions["SF"] },
            new Player { Name = "Giannis Antetokounmpo", Age = 30, TeamId = teams["Milwaukee Bucks"], PositionId = positions["PF"] },
            new Player { Name = "Anthony Edwards", Age = 24, TeamId = teams["Minnesota Timberwolves"], PositionId = positions["SG"] },
            new Player { Name = "Zion Williamson", Age = 24, TeamId = teams["New Orleans Pelicans"], PositionId = positions["PF"] },
            new Player { Name = "Jalen Brunson", Age = 28, TeamId = teams["New York Knicks"], PositionId = positions["PG"] },
            new Player { Name = "Shai Gilgeous-Alexander", Age = 27, TeamId = teams["Oklahoma City Thunder"], PositionId = positions["PG"] },
            new Player { Name = "Paolo Banchero", Age = 22, TeamId = teams["Orlando Magic"], PositionId = positions["PF"] },
            new Player { Name = "Joel Embiid", Age = 31, TeamId = teams["Philadelphia 76ers"], PositionId = positions["C"] },
            new Player { Name = "Devin Booker", Age = 28, TeamId = teams["Phoenix Suns"], PositionId = positions["SG"] },
            new Player { Name = "Anfernee Simons", Age = 26, TeamId = teams["Portland Trail Blazers"], PositionId = positions["SG"] },
            new Player { Name = "De'Aaron Fox", Age = 27, TeamId = teams["Sacramento Kings"], PositionId = positions["PG"] },
            new Player { Name = "Victor Wembanyama", Age = 21, TeamId = teams["San Antonio Spurs"], PositionId = positions["C"] },
            new Player { Name = "Scottie Barnes", Age = 24, TeamId = teams["Toronto Raptors"], PositionId = positions["SF"] },
            new Player { Name = "Lauri Markkanen", Age = 28, TeamId = teams["Utah Jazz"], PositionId = positions["PF"] },
            new Player { Name = "Jordan Poole", Age = 26, TeamId = teams["Washington Wizards"], PositionId = positions["SG"] }
        );

        context.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();