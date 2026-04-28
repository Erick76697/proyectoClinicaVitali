using API_Biblioteca.Autenticación;
using APIGestionClinicaVitali.Models;
using Microsoft.AspNetCore.Mvc;
using proyectoClinicaVitali.data;

namespace proyectoClinicaVitali.Controllers
{
    [BasicAuthentication]
    [Route("api/[controller]")]
    [ApiController]
    public class PacienteController : Controller
    {
        pacienteQuery pacienteQuery = new pacienteQuery();
        public PacienteController()
        {
            pacienteQuery = new pacienteQuery();
        }
        // GET: PacienteController
        [HttpGet]
        public List<Paciente> Get()
        {
            List<Paciente> pacientes = pacienteQuery.GetPacientes();
            return pacientes;
        }



        [HttpGet("{cedula}")]
        public Paciente Get(string cedula)
        {
            Paciente paciente= pacienteQuery.BuscarPaciente(cedula);
            return paciente;
        }



        [HttpPost]
        public void Post([FromBody] Paciente paciente)
        {
            pacienteQuery.AgregarPaciente(paciente);
        }




        [HttpPut("{id}")]
        public void Put(string id, [FromBody] Paciente paciente)
        {
            pacienteQuery.ActualizarPaciente(id, paciente);
           
        }


        // DELETE api/<EstudianteController>/5
        [HttpDelete("{id}")]
        public void Delete(string id)
        {
            pacienteQuery.InactivarPaciente(id);
        }

        
    }
}
