using API_Biblioteca.Autenticación;
using Microsoft.AspNetCore.Mvc;
using proyectoClinicaVitali.data;
using proyectoClinicaVitali.Models;

namespace proyectoClinicaVitali.Controllers
{
    [BasicAuthentication]
    [Route("api/[controller]")]
    [ApiController]
    public class MedicoController : Controller
    {
        MedicoQuery medicoQuery = new MedicoQuery();

        //GET: api/Medico
        [HttpGet]
        public List<Medico> Get()
        {
            List<Medico> medicos = medicoQuery.GetMedicos();
            return medicos;
        }

        //GET: api/Medico/5
        [HttpGet("{id}")]
        public Medico Get(string id)
        {
            Medico medico = medicoQuery.BuscarMedico(id);
            return medico;
        }

        // POST: api/Medico
        [HttpPost]
        public void Post([FromBody] Medico medico)
        {
            medicoQuery.AgregarMedico(medico);
        }

        [HttpPut("{id}")]
        public void Put(string id, [FromBody] Medico medico)
        {
           medicoQuery.ActualizarMedico(id, medico);

        }


        // DELETE api/<EstudianteController>/5
        [HttpDelete("{id}")]
        public void Delete(string id)
        {
            medicoQuery.InactivarMedico(id);
        }



    }
}
