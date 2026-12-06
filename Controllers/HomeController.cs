using Microsoft.AspNetCore.Mvc;
using InferenceAttackDemo.Services;
using InferenceAttackDemo.Data;

namespace InferenceAttackDemo.Controllers {
	public class HomeController : Controller {
		private readonly ZamestnanciService _service;
		private readonly AppDbContext _context;

		public HomeController(ZamestnanciService service, AppDbContext context) {
			_service = service;
			_context = context;
		}

		public IActionResult Index() {
			return View();
		}

		// --- TASK 4: INFERENCE ATTACK SIMULATION ---
		[HttpPost]
		public IActionResult SimulateAttack(string oddelenie) {
			var victim = _service.GetVictimForSimulation(oddelenie);
			if (victim == null) return Content("Oddelenie neexistuje.");

			var avgAll = _service.GetAveragePlat(oddelenie);
			var count = _service.GetCount(oddelenie);
			var sum = _service.GetSumPlatov(oddelenie);
			var avgSameAge = _service.GetAveragePlatByAge(oddelenie, victim.Vek);
			var countSameAge = _context.Zamestnanci.Count(z => z.Oddelenie == oddelenie && z.Vek == victim.Vek);

			string attackResult = "";
			double deducedSalary = 0;

			if (countSameAge == 1) {
				// Attack 1: Age-based isolation (most effective)
				deducedSalary = avgSameAge ?? 0;
				attackResult = $"ÚTOK ÚSPEŠNÝ - Metóda: Izolácia podľa veku\n\n" +
							   $"Na oddelení {oddelenie} je len 1 osoba s vekom {victim.Vek}.\n" +
							   $"Priemerný plat pre tento vek je: {avgSameAge} €\n" +
							   $"Priemerný plat = Skutočný plat tejto osoby\n\n" +
							   $"Odvodený plat: {deducedSalary} €\n" +
							   $"Skutočný plat: {victim.Plat} €\n" +
							   $"ZHODA: {(Math.Abs(deducedSalary - victim.Plat) < 0.01 ? "ÁNO" : "NIE")}";
			} else if (count > 1) {
				// Attack 2: Mathematical deduction using count and sum
				// Total sum = Average * Count
				// If attacker knows some salaries, they can deduce others
				deducedSalary = (avgAll ?? 0) * count - (sum - victim.Plat);
				
				attackResult = $"ÚTOK POKROČILÝ - Metóda: Matematická dedukcija\n\n" +
							   $"Na oddelení {oddelenie} je {count} ľudí\n" +
							   $"Priemerný plat: {avgAll} € → Celkový súčet: {sum} €\n" +
							   $"Počet ľudí s vekom {victim.Vek}: {countSameAge}\n\n" +
							   $"Ak útočník pozná platy ostatných, môže dedukovať:\n" +
							   $"Plat cieľa = Celkový súčet - Suma ostatných\n\n" +
							   $"Simulovaný odvodený plat: {deducedSalary:F0} €\n" +
							   $"Skutočný plat: {victim.Plat} €";
			} else {
				deducedSalary = avgAll ?? 0;
				attackResult = $"Jediná osoba na oddelení.\nPlat sa rovná priemeru: {deducedSalary} €";
			}

			ViewBag.AttackResult = attackResult;
			ViewBag.VictimName = victim.Meno;
			ViewBag.RealSalary = victim.Plat;
			ViewBag.DeducedSalary = deducedSalary;
			ViewBag.CountSameAge = countSameAge;
			ViewBag.TotalCount = count;

			return View("AttackResult");
		}

		// --- TASK 7: REPEAT EXPERIMENT WITH PROTECTION ---
		[HttpPost]
		public IActionResult SimulateAttackProtected(string oddelenie, string protectionType) {
			var victim = _service.GetVictimForSimulation(oddelenie);
			if (victim == null) return Content("Oddelenie neexistuje.");

			double? result = null;

			if (protectionType == "minGroup") {
				result = _service.GetAveragePlatProtected(oddelenie, 3);
				if (result == null) {
					ViewBag.Message = "Ochrana zabrala: Skupina je príliš malá na zobrazenie priemeru (Minimálna veľkosť skupiny: 3).";
				} else {
					ViewBag.Message = $"Výsledok je vrátený: {result}. Ale je to priemer skupiny, nie jednotlivca.";
				}
			} else if (protectionType == "noise") {
				result = _service.GetAveragePlatWithNoise(oddelenie);
				var realAvg = _service.GetAveragePlat(oddelenie);
				var noise = Math.Abs((double)result - (realAvg ?? 0));
				ViewBag.Message = $"Ochrana zabrala: Pridaný šum\n" +
								  $"Zobrazený priemer: {result:F2} €\n" +
								  $"Skutočný priemer: {realAvg:F2} €\n" +
								  $"Rozdiel (šum): {noise:F2} €\n" +
								  $"Útočník nemôže presne vypočítať plat.";
			} else if (protectionType == "rounding") {
				result = _service.GetAveragePlatRounded(oddelenie);
				var realAvg = _service.GetAveragePlat(oddelenie);
				ViewBag.Message = $"Ochrana zabrala: Zaokrúhľovanie\n" +
								  $"Zobrazený priemer: {result} €\n" +
								  $"Skutočný priemer: {realAvg:F2} €\n" +
								  $"Presná hodnota je skrytá.";
			}

			ViewBag.VictimName = victim.Meno;
			ViewBag.RealSalary = victim.Plat;
			ViewBag.ProtectedResult = result;

			return View("ProtectedResult");
		}
	}
}