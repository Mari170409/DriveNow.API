using DriveNow.API.Data;
using DriveNow.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace DriveNow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : Controller
    {
        private readonly AppDbContext _context;

        public ClientesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetPaciente()
        {
            var pacientes = _context.Clientes.ToList();
            return Ok(pacientes);
        }

        [HttpGet("{id}")]
        public IActionResult GetCliente(int id)
        {
            var paciente = _context.Clientes.Find(id);
            if (paciente == null)
            {
                return NotFound();
            }
            return Ok(paciente);
        }

        [HttpPost]
        public async Task<ActionResult<Cliente>> PostPessoa(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCliente), new { id = cliente.Id }, cliente);

        }

        [HttpPut]
        public async Task<IActionResult> PutPaciente(Cliente cliente)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var clienteExistente = await _context.Clientes.FindAsync(cliente.Id);

            if (clienteExistente == null)
            {
                return NotFound();
            }

            clienteExistente.Nome = cliente.Nome;
            clienteExistente.Email = cliente.Email;
            clienteExistente.Cpf = cliente.Cpf;

            _context.Update(clienteExistente);
            await _context.SaveChangesAsync();
            return Ok(clienteExistente);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteCliente(int id)
        {
            var cliente = _context.Clientes.Find(id);
            if (cliente == null)
            {
                return NotFound();
            }
            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
