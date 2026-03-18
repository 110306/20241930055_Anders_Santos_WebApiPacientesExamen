namespace PacientesApi.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using PacientesApi.Models;
    using PacientesApi.Repositories;

    [ApiController]
    [Route("api/[controller]")]
    public class PacientesController : ControllerBase
    {
        private readonly IPacienteRepository _repository;

        public PacientesController(IPacienteRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_repository.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var paciente = _repository.GetById(id);
            if (paciente == null)
                return NotFound();

            return Ok(paciente);
        }

        [HttpPost]
        public IActionResult Add(Paciente paciente)
        {
            _repository.Add(paciente);
            return Ok();
        }

        [HttpPut]
        public IActionResult Update(Paciente paciente)
        {
            _repository.Update(paciente);
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _repository.Delete(id);
            return Ok();
        }
    }
}
