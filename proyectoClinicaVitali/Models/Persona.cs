namespace APIGestionClinicaVitali.Models
{
    public class Persona
    {
        public string Id { get; set; } 
        public string Nombre { get; set; }
        public string Cedula { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Genero { get; set; }
        public string Direccion { get; set; }
        public int Telefono { get; set; }
        public string Correo { get; set; }
        public bool EstadoClinico { get; set; }
        
        public Persona(string id, string nombre, string cedula, DateTime fechaNacimiento, string genero, string direccion, int telefono, string correo, bool estadoClinico)
        {
            this.Id = id;
            this.Nombre = nombre;
            this.Cedula = cedula;
            this.FechaNacimiento = fechaNacimiento;
            this.Genero = genero;
            this.Direccion = direccion;
            this.Telefono = telefono;
            this.Correo = correo;
            this.EstadoClinico = estadoClinico;
        }




    }
}
