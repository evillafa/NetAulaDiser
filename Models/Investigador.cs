namespace InvestigadoresAPI.Models
{
    public class Investigador
    {
        public int Id { get; set; }
        public string NombreInvestigador { get; set; } = string.Empty;
        public string Sexo { get; set; } = string.Empty;
        public string NivelSni { get; set; } = string.Empty;
        public string Nacionalidad { get; set; } = string.Empty;
        public int Edad { get; set; }
        public string AreaInvestigacion { get; set; } = string.Empty;
    }
}
