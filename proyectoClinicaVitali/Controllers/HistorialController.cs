using API_Biblioteca.Autenticación;
using Microsoft.AspNetCore.Mvc;
using proyectoClinicaVitali.data;
using proyectoClinicaVitali.Models;

namespace proyectoClinicaVitali.Controllers
{
    [BasicAuthentication]
    [Route("api/[controller]")]
    [ApiController]
    public class HistorialController : Controller
    {
        HistorialQuery historialQuery = new HistorialQuery();

        // GET: api/Historial}
        [HttpGet]
        public List<HistorialClinico> Get()
        {
            List<HistorialClinico> historialClinicos = historialQuery.GetHistorialClinicos();
            return historialClinicos;
        }

        // GET: api/Historial/5
        [HttpGet("{id}")]
        public HistorialClinico Get(string id)
        {
            HistorialClinico historialClinico = historialQuery.BuscarHistorialClinico(id);
            return historialClinico;
        }


        // POST: api/Historial
        [HttpPost]
        public void Post([FromBody] HistorialClinico historialClinico)
        {
            historialQuery.AgregarHistorialClinico(historialClinico);
        }

        // PUT 
        [HttpPut("{id}")]
        public void Put(string id, [FromBody] HistorialClinico historial)
        {
            historialQuery.ActualizarHistorialClinico(id, historial);

        }

        //DELETE
        [HttpDelete("{id}")]
        public void Delete(string id)
        {
            historialQuery.EliminarHistoriaClinico(id);
        }
    };

}
