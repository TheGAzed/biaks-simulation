using Microsoft.EntityFrameworkCore;
using InferenceAttackDemo.Models;

namespace InferenceAttackDemo.Data {
	public class AppDbContext : DbContext {
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

		public DbSet<Zamestnanec> Zamestnanci { get; set; }

		// Helper to seed data
		public static void SeedData(AppDbContext context) {
			if (!context.Zamestnanci.Any()) {
				var employees = new[] {
					new Zamestnanec { Id = 1, Meno = "Ján Novák", Oddelenie = "IT", Vek = 28, Plat = 2800 },
					new Zamestnanec { Id = 2, Meno = "Peter Kováč", Oddelenie = "IT", Vek = 28, Plat = 3200 },
					new Zamestnanec { Id = 3, Meno = "Mária Veselá", Oddelenie = "IT", Vek = 31, Plat = 3000 },
					new Zamestnanec { Id = 4, Meno = "Zuzana Biela", Oddelenie = "IT", Vek = 28, Plat = 2600 },
					new Zamestnanec { Id = 5, Meno = "Tomáš Šťastný", Oddelenie = "HR", Vek = 42, Plat = 2400 },
					new Zamestnanec { Id = 6, Meno = "Lucia Kráľová", Oddelenie = "HR", Vek = 38, Plat = 2300 },
					new Zamestnanec { Id = 7, Meno = "Martin Malý", Oddelenie = "HR", Vek = 42, Plat = 2500 },
					new Zamestnanec { Id = 8, Meno = "Eva Veľká", Oddelenie = "Sales", Vek = 33, Plat = 2900 },
					new Zamestnanec { Id = 9, Meno = "Stanislav Horváth", Oddelenie = "Sales", Vek = 29, Plat = 2700 },
					new Zamestnanec { Id = 10, Meno = "Anna Kuchta", Oddelenie = "Sales", Vek = 33, Plat = 2800 },
					new Zamestnanec { Id = 11, Meno = "Miroslav Pavlíček", Oddelenie = "Sales", Vek = 33, Plat = 3100 },
					new Zamestnanec { Id = 12, Meno = "Helena Dubová", Oddelenie = "Marketing", Vek = 26, Plat = 2200 },
					new Zamestnanec { Id = 13, Meno = "Daniel Čech", Oddelenie = "Marketing", Vek = 32, Plat = 2400 },
					new Zamestnanec { Id = 14, Meno = "Viera Poláčková", Oddelenie = "Marketing", Vek = 40, Plat = 2600 },
					new Zamestnanec { Id = 15, Meno = "Lukáš Štepán", Oddelenie = "IT", Vek = 24, Plat = 2500 },
					new Zamestnanec { Id = 16, Meno = "Katarína Fedor", Oddelenie = "IT", Vek = 29, Plat = 2900 },
					new Zamestnanec { Id = 17, Meno = "Igor Baláž", Oddelenie = "HR", Vek = 48, Plat = 2600 },
					new Zamestnanec { Id = 18, Meno = "Renáta Valentová", Oddelenie = "HR", Vek = 35, Plat = 2350 },
					new Zamestnanec { Id = 19, Meno = "Vladimír Jančok", Oddelenie = "Sales", Vek = 33, Plat = 3000 },
					new Zamestnanec { Id = 20, Meno = "Silvia Mrázová", Oddelenie = "Sales", Vek = 28, Plat = 2650 },
					new Zamestnanec { Id = 21, Meno = "Matej Czirjak", Oddelenie = "Marketing", Vek = 27, Plat = 2300 },
					new Zamestnanec { Id = 22, Meno = "Petra Molnárová", Oddelenie = "Marketing", Vek = 38, Plat = 2550 },
					new Zamestnanec { Id = 23, Meno = "Róbert Szabó", Oddelenie = "IT", Vek = 36, Plat = 3100 },
					new Zamestnanec { Id = 24, Meno = "Marta Koláčková", Oddelenie = "IT", Vek = 33, Plat = 2950 },
					new Zamestnanec { Id = 25, Meno = "Vladislav Duda", Oddelenie = "HR", Vek = 52, Plat = 2700 },
					new Zamestnanec { Id = 26, Meno = "Zdenka Šimková", Oddelenie = "Sales", Vek = 41, Plat = 2850 },
					new Zamestnanec { Id = 27, Meno = "Jozef Lipták", Oddelenie = "Sales", Vek = 37, Plat = 2800 },
					new Zamestnanec { Id = 28, Meno = "Božena Adamčíková", Oddelenie = "Marketing", Vek = 44, Plat = 2700 },
					new Zamestnanec { Id = 29, Meno = "Pavel Krajčovič", Oddelenie = "IT", Vek = 39, Plat = 3250 },
					new Zamestnanec { Id = 30, Meno = "Dominika Tomášová", Oddelenie = "Marketing", Vek = 30, Plat = 2450 }
				};

				foreach (var employee in employees) {
					context.Zamestnanci.Add(employee);
				}
				context.SaveChanges();
			}
		}
	}
}