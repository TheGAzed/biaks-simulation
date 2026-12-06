using InferenceAttackDemo.Data;
using InferenceAttackDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace InferenceAttackDemo.Services {
	public class ZamestnanciService {
		private readonly AppDbContext _context;

		public ZamestnanciService(AppDbContext context) {
			_context = context;
		}

		// --- TASK 3: DIRECT QUERY FORBIDDEN ---
		// Note: We intentionally DO NOT create a method like GetZamestnanecById(int id) 
		// that returns the full object, because displaying 'Plat' is forbidden.

		// --- TASK 2 & 4: AGGREGATE QUERIES (Used for Attack) ---

		// 1. Počet záznamov (Count)
		public int GetCount(string oddelenie) {
			return _context.Zamestnanci.Count(z => z.Oddelenie == oddelenie);
		}

		// 2. Priemerný plat (Average)
		public double? GetAveragePlat(string oddelenie) {
			var query = _context.Zamestnanci.Where(z => z.Oddelenie == oddelenie);
			if (!query.Any()) return null;
			return query.Average(z => z.Plat);
		}

		// 3. Súčet platov (Sum)
		public double GetSumPlatov(string oddelenie) {
			return _context.Zamestnanci.Where(z => z.Oddelenie == oddelenie).Sum(z => z.Plat);
		}

		// 4. Filtrované výsledky (napr. podľa oddelenia a veku)
		public double? GetAveragePlatByAge(string oddelenie, int vek) {
			var query = _context.Zamestnanci.Where(z => z.Oddelenie == oddelenie && z.Vek == vek);
			if (!query.Any()) return null;
			return query.Average(z => z.Plat);
		}

		// --- TASK 6: PROTECTED QUERIES (Defensive Mechanisms) ---

		// Protection 1: Minimum Group Size (K-Anonymity)
		public double? GetAveragePlatProtected(string oddelenie, int minGroupSize = 3) {
			var query = _context.Zamestnanci.Where(z => z.Oddelenie == oddelenie);

			// Defense: Do not return data if the group is too small
			if (query.Count() < minGroupSize)
				return null;

			return query.Average(z => z.Plat);
		}

		// Protection 2: Adding Random Noise (Differential Privacy approximation)
		public double? GetAveragePlatWithNoise(string oddelenie) {
			var query = _context.Zamestnanci.Where(z => z.Oddelenie == oddelenie);
			if (!query.Any()) return null;

			var realAverage = query.Average(z => z.Plat);

			// Defense: Add noise between -50 and +50 to blur the exact value
			var random = new Random();
			var noise = random.NextDouble() * 100 - 50;

			return realAverage + noise;
		}

		// Protection 3: Rounding results
		public double? GetAveragePlatRounded(string oddelenie) {
			var query = _context.Zamestnanci.Where(z => z.Oddelenie == oddelenie);
			if (!query.Any()) return null;

			var realAverage = query.Average(z => z.Plat);

			// Defense: Round to nearest 100
			return Math.Round(realAverage / 100) * 100;
		}

		// Helper for the view to get the "Attacked" person (for simulation purposes only)
		// In a real app, you wouldn't expose this.
		public Zamestnanec GetVictimForSimulation(string oddelenie) {
			return _context.Zamestnanci.FirstOrDefault(z => z.Oddelenie == oddelenie);
		}
	}
}