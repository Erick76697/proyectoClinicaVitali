namespace proyectoClinicaVitali.Models
{
    public class Medico
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Nombre { get; set; }
        public string CedulaProfesional { get; set; }
        public string Especialidad { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string HorarioConsulta { get; set; }
        public string Estado { get; set; }

        public Medico(
            string id,
            string nombre,
            string cedulaProfesional,
            string especialidad,
            string telefono,
            string correo,
            string horarioConsulta,
            string estado)
        {
            Id = id;
            Nombre = nombre;
            CedulaProfesional = cedulaProfesional;
            Especialidad = especialidad;
            Telefono = telefono;
            Correo = correo;
            HorarioConsulta = horarioConsulta;
            Estado = estado;
        }
    }
}
