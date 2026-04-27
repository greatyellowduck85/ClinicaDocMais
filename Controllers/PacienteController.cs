using ClinicaDocMais.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaDocMais.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PacienteController : Controller
    {
        public static List<PacienteModel> listaPaciente = new List<PacienteModel>();

        //cadastrarPaciente
        [HttpPost("cadastrarpaciente")]
        public async Task<IActionResult> CadastrarPaciente([FromBody] PacienteModel pacienteCadastrado)
        {
            try
            {
                listaPaciente.Add(pacienteCadastrado);
                return Created();
            }
            catch (Exception ex)
            { 
                return BadRequest("Erro Inesperado: "+ex.Message);
            }
        }
       
        [HttpGet("listarpacientes")]
        public List<PacienteModel> listarPaciente()
        {
            return listaPaciente;
        }

        [HttpGet("buscaPaciente/{nome}")]
        public async Task<IActionResult> BuscarPaciente(string nome)
        {
            try
            {
                var listaBuscaPaciente = await _context.Pacientes.Where(p => p.nome.Contains(nome)).ToListAsync();
                return Ok(listaBuscaPaciente);

            }catch(Exception ex)
            {
                return BadRequest("Erro. " + ex.Message);
            }
               
        }

        [HttpPut("editarPaciente/{id}")]
        public string editarPaciente([FromBody] PacienteModel pacienteEditado, string id) 
        {
            foreach (var paciente in listaPaciente)
            {
                if (paciente.cpf==id)
                {
                    paciente.cpf = pacienteEditado.cpf;
                    paciente.nome = pacienteEditado.nome;
                    paciente.telefone = pacienteEditado.telefone;
                    paciente.email = pacienteEditado.email;
                    paciente.dataNascimento = pacienteEditado.dataNascimento;
                    paciente.endereco = pacienteEditado.endereco;
                    return $"Paciente {paciente.nome}, cpf anterior: {id} editado com sucesso";
                }
            }

            return "Paciente não encontrado.";
        }

        [HttpDelete("deletarPaciente/{id}")]
        public async Task<IActionResult> deletarPaciente(string id)
        {
            try
            {
                PacienteModel? pacienteEncontrado = await _context.Paciente.FindAsync(cpf);
                if (pacienteEncontrado == null)
                {
                    _context.Pacientes.Remove(pacienteEncontrado);
                    await _context.SaveChangesAsync();
                    return NoContent();
                }
                else
                {
                    throw new Exception($"Paciente de CPF: {id} não existe");
                }
            } 
            catch (Exception ex)
            {
                return BadRequest{"Erro. " + ex.Message};
            }
        }
    }
}
