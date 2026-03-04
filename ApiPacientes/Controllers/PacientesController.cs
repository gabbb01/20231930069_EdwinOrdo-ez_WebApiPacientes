using ApiPacientes.Entities;
using ApiPacientes.Features.Pacientes;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiPacientes.Controllers
{
    [Route("api/Pacientes")]
    [ApiController]
    public class PacientesController : ControllerBase
    {
        private readonly PacientesAppService pacientesAppService;
        public PacientesController(PacientesAppService pacientesAppService)
        {
            this.pacientesAppService = pacientesAppService;
        }

        [HttpGet]
        [Route("Pacientes")]
        public IActionResult ObtenerPacientes()
        {
            List<Paciente> pacientes = pacientesAppService.ObtenerJugadores();
            return Ok(pacientes);
        }

        [HttpPost]
        [Route("AgregarPaciente")]
        public IActionResult GuadarPaciente([FromBody] Paciente paciente)
        {
            pacientesAppService.GuadarPaciente(paciente);
            return Ok("Paciente agregado exitosamente.");
        }

        [HttpPut]
        [Route("ActualizarPaciente")]
        public IActionResult ActualizarPaciente([FromBody] Paciente paciente)
        {
            pacientesAppService.ActualizarPaciente(paciente);
            return Ok("Paciente actualizado exitosamente");
        }

        [HttpDelete]
        [Route("EliminarPaciente/{id}")]
        public IActionResult EliminarPaciente([FromRoute] int id)
        {
            pacientesAppService.EliminarPaciente(id);
            return Ok("Paciente eliminado exitosamente");
        }
    }
}
