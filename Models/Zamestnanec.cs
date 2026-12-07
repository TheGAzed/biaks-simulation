using System.ComponentModel.DataAnnotations;

namespace InferenceAttackDemo.Models {
	public class Zamestnanec {
		[Key]
		public int Id { get; set; }
		public string Meno { get; set; }
		public string Oddelenie { get; set; }
		public int Vek { get; set; }
		public double Plat { get; set; }
	}
}