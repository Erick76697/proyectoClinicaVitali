namespace proyectoClinicaVitali.Models
{
    public class HistorialClinico
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string IdPaciente { get; set; }
        public string IdMedico { get; set; }
        public string Diagnostico { get; set; }
        public string Tratamiento { get; set; }
        public DateTime FechaConsulta { get; set; }

        public HistorialClinico(
            string id,
            string idPaciente,
            string idMedico,
            string diagnostico,
            string tratamiento,
            DateTime fechaConsulta)
        {
            Id = id;
            IdPaciente = idPaciente;
            IdMedico = idMedico;
            Diagnostico = diagnostico;
            Tratamiento = tratamiento;
            FechaConsulta = fechaConsulta;
        }
    }
}
