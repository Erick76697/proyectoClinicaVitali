namespace APIGestionClinicaVitali.Models
{
    public class Paciente: Persona
    {
        public string Categoria{ get; set; }
        public Paciente(string id, string nombre, string cedula, DateTime fechaNacimiento, string genero, string direccion, int telefono, string correo, string categoria, bool estadoClinico) 
            : base(id, nombre, cedula, fechaNacimiento, genero, direccion, telefono, correo, estadoClinico)
        {
            Categoria = categoria;

        }

       
    }
}
