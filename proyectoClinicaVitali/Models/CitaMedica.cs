 namespace APIGestionClinicaVitali.Models
    {
        public class CitaMedica
        {
            public string Id { get; set; } = Guid.NewGuid().ToString("N");
            public string IdPaciente { get; set; }
            public string IdMedico { get; set; }
            public DateTime Fecha { get; set; }
            public string Hora { get; set; }
            public string Especialidad { get; set; }
            public string Estado { get; set; }


            public CitaMedica(string id, string idPaciente, string idMedico, DateTime fecha, string hora, string especialidad, string estado)
            {
                Id = id;
                IdPaciente = idPaciente;
                IdMedico = idMedico;
                Fecha = fecha;
                Hora = hora;
                Especialidad = especialidad;
                Estado = estado;
            }
        }
    }
