using API_Biblioteca.Autenticación;
using APIGestionClinicaVitali.Data;
using APIGestionClinicaVitali.Models;
using Microsoft.AspNetCore.Mvc;


namespace proyectoClinicaVitali.Controllers
{
    [BasicAuthentication]
    [Route("api/[controller]")]
    [ApiController]
    public class CitaMedicaController : Controller
    {

        citaMedicaQuery citaMedicaQuery = new citaMedicaQuery();
        public CitaMedicaController()
        {
            citaMedicaQuery = new citaMedicaQuery();
        }


        // GET:TODOS
        [HttpGet]
        public List<CitaMedica> Get()
        {
            List<CitaMedica> citas = citaMedicaQuery.GetCitas();
            return citas;
        }


        //GET: con ID)
        [HttpGet("{id}")]
        public CitaMedica Get(string id)
        {
            CitaMedica cita = citaMedicaQuery.BuscarCitaMedica(id);
            return cita;
        }



        // POST:

        [HttpPost]
        public void Post([FromBody] CitaMedica citaMedica)
        {
            citaMedicaQuery.AgregarCita(citaMedica);
        }

        [HttpPut("{id}")]
        public void Put(string id, [FromBody] CitaMedica citaMedica)
        {
            citaMedicaQuery.ActualizarCita(id, citaMedica);
            
        }



        // DELETE 
        [HttpDelete("{id}")]
        public void Delete(string id)
        {
            citaMedicaQuery.InactivarCita(id);
        }

    }
}
