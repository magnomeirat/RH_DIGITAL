using API_RH_DIGITAL.Models.Classes;
using API_RH_DIGITAL.Models.Contexto;
using API_RH_DIGITAL.Models.Dtos;
using API_RH_DIGITAL.Models.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API_RH_DIGITAL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class EmpresaController : ControllerBase
    {

        private readonly AppDbContext _context;

        public EmpresaController(AppDbContext context)
        {
            _context = context;

        }

        [HttpGet]
        public async Task<ActionResult<List<Empresa>>> GetEmpresas([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 10;

                var totalEmpresas = await _context.Empresas.CountAsync();
                var empresas = await _context.Empresas
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                if (empresas == null || empresas.Count == 0)
                    return NotFound("Nenhuma empresa encontrada nesta página.");

                // Retornar também dados de paginação
                var result = new
                {
                    TotalItems = totalEmpresas,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling(totalEmpresas / (double)pageSize),
                    Items = empresas
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        // GET: api/empresa/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Empresa>> GetEmpresa(int id)
        {
            try
            {
                var empresa = await _context.Empresas.FindAsync(id);

                if (empresa == null)
                    return NotFound($"Empresa com ID {id} não encontrada.");

                return Ok(empresa);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        // POST: api/empresa
        [HttpPost]
        public async Task<ActionResult<Empresa>> CreateEmpresa([FromBody] NovaEmpresaDto empresa)
        {
            try
            {
                if (empresa == null)
                    return BadRequest("Dados inválidos.");

                // 1) Validação estrutural do CNPJ
                if (!CnpjUtils.IsValid(empresa.Cnpj))
                    return BadRequest("CNPJ inválido.");

                var _existeEmpresa = await _context.Empresas.FirstOrDefaultAsync(e => e.Cnpj == empresa.Cnpj);

                if (_existeEmpresa != null)
                {
                    return Conflict("Já existe uma empresa cadastrada com este CNPJ.");
                }



                Empresa novaEmpresa = new Empresa { Cnpj = empresa.Cnpj, RazaoSocial = empresa.RazaoSocial, NomeFantasia = empresa.NomeFantasia, DataCadastro = DateTime.Now };

                _context.Empresas.Add(novaEmpresa);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetEmpresa), new { id = novaEmpresa.Id }, novaEmpresa);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }


        // POST: api/empresa
        [HttpPost("/api/empresas")]
        public async Task<ActionResult<Empresa>> CreateEmpresas([FromBody] List<NovaEmpresaDto> empresas)
        {

            foreach (var empresa in empresas)
            {
                try
                {
                    if (empresa == null)
                        return BadRequest("Dados inválidos.");

                    // 1) Validação estrutural do CNPJ
                    if (!CnpjUtils.IsValid(empresa.Cnpj))
                        return BadRequest("CNPJ inválido.");

                    var _existeEmpresa = await _context.Empresas.FirstOrDefaultAsync(e => e.Cnpj == empresa.Cnpj);

                    if (_existeEmpresa != null)
                    {
                        return Conflict("Já existe uma empresa cadastrada com este CNPJ.");
                    }



                    Empresa novaEmpresa = new Empresa { Cnpj = empresa.Cnpj, RazaoSocial = empresa.RazaoSocial, NomeFantasia = empresa.NomeFantasia, DataCadastro = DateTime.Now };

                    _context.Empresas.Add(novaEmpresa);
                    await _context.SaveChangesAsync();


                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Erro interno: {ex.Message}");
                }
            }
            return Ok();

        }

        // PUT: api/empresa/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmpresa(int id, [FromBody] AlteraEmpresaDto empresa)
        {
            try
            {
                if (id != empresa.Id)
                    return BadRequest("ID da URL difere do corpo da requisição.");


                var empCompara = await _context.Empresas.FirstOrDefaultAsync(e => e.Cnpj == empresa.Cnpj && e.Id != id);
                if (empCompara != null)
                {
                    return Conflict("Já existe uma empresa cadastrada com este CNPJ.");
                }

                var emp = await _context.Empresas.FirstOrDefaultAsync(e => e.Id == id);

                if (emp == null)
                {
                    return NotFound("A empresa informada não existe para atualização");

                }

                emp.RazaoSocial = empresa.RazaoSocial;
                emp.NomeFantasia = empresa.NomeFantasia;
                emp.Cnpj = empresa.Cnpj;
                emp.DataInativacao = empresa.DataInativacao;




                await _context.SaveChangesAsync();

                return NoContent(); // 204
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmpresaExists(id))
                    return NotFound($"Empresa com ID {id} não encontrada.");
                else
                    throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        // DELETE: api/empresa/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmpresa(int id)
        {
            try
            {
                var empresa = await _context.Empresas.FindAsync(id);

                if (empresa == null)
                    return NotFound($"Empresa com ID {id} não encontrada.");

                if (empresa.Funcionarios != null || empresa.Usuarios != null)
                {
                    return Conflict("Esta empresa não pode ser excluída porque já possui funcionários cadastrados!");
                }

                _context.Empresas.Remove(empresa);
                await _context.SaveChangesAsync();

                return NoContent(); // 204
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        private bool EmpresaExists(int id)
        {
            return _context.Empresas.Any(e => e.Id == id);

        }
    }
}
