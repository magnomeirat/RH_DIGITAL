using API_RH_DIGITAL.Models;
using API_RH_DIGITAL.Models.Classes;
using API_RH_DIGITAL.Models.Contexto;
using API_RH_DIGITAL.Models.Dtos;
using API_RH_DIGITAL.Models.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_RH_DIGITAL.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin, Empresa")]
    [ApiController]
    public class FuncionarioController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FuncionarioController(AppDbContext context)
        {
            _context = context;

        }

        [HttpGet]
        public async Task<ActionResult<List<Funcionario>>> GetFuncionarios([FromRoute] int empresa,[FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 10;

                var totalFuncionarios = await _context.Funcionarios.Where(e=> e.EmpresaId == empresa).CountAsync();

                var funcionarios = await _context.Funcionarios.Where(e => e.EmpresaId == empresa)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                if (funcionarios == null || funcionarios.Count == 0)
                    return NotFound("Nenhuma empresa encontrada nesta página.");

                // Retornar também dados de paginação
                var result = new
                {
                    TotalItems = totalFuncionarios,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling(totalFuncionarios / (double)pageSize),
                    Items = funcionarios
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        // GET: api/funcionarios/5
        [HttpGet("{empresaId}")]
        public async Task<ActionResult<List<Funcionario>>> GetFuncionarios(int empresaId)
        {
            try
            {
                var funcionarios = await _context.Funcionarios.Where(e=> e.EmpresaId == empresaId).ToListAsync();

                if (funcionarios == null)
                    return NotFound($"Nenhum funcionario da Empresa {empresaId} foi encontrado.");

                return Ok(funcionarios);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }


        // GET: api/funcionarios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Funcionario>> GetFuncionario(int id)
        {
            try
            {
                var funcionario = await _context.Funcionarios.FirstOrDefaultAsync(e => e.Id == id);

                if (funcionario == null)
                    return NotFound($"Nenhum funcionario com o {id} foi encontrado.");

                return Ok(funcionario);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        // POST: api/funcionario
        [HttpPost]
        public async Task<ActionResult<Funcionario>> CreatFuncionario([FromBody] NovoFuncionarioDto funcionario)
        {
            try
            {
                if (funcionario == null)
                    return BadRequest("Dados inválidos.");

                if (funcionario?.Pessoa == null)
                    return BadRequest("Funcionário não possui dados de Pessoa.");

                // 1) Validação estrutural do CNPJ
                if (!CpfUtils.IsValid(funcionario.Pessoa.Cpf))
                    return BadRequest("CPF inválido.");

                var _existeFuncioario = await _context.Funcionarios.FirstOrDefaultAsync(e => e.Pessoa.Cpf == funcionario.Pessoa.Cpf && funcionario.EmpresaId == e.EmpresaId);

                if (_existeFuncioario != null)
                {
                    return Conflict("Já existe um funcionário cadastrado com este CPF.");
                }

                var pessoaId = _context.Pessoas.Find(funcionario.Pessoa.Cpf).Id;

                if(pessoaId == null)
                {
                    var novaPessoa = new Pessoa
                    {
                        Cpf = funcionario.Pessoa.Cpf,
                        Nome = funcionario.Pessoa.Nome,
                        DataNascimento = funcionario.Pessoa.DataNascimento,
                        DataCadastro = DateTime.Now,NomeSocial = funcionario.Pessoa.NomeSocial,
                        Sexo = funcionario.Pessoa.Sexo,
                        
                    };
                    _context.Pessoas.Add(novaPessoa);
                    await _context.SaveChangesAsync();
                    pessoaId = novaPessoa.Id;

                }


                Funcionario novoFuncionario = new Funcionario { 
                    Email = funcionario.Email,
                    DataContratacao = funcionario.DataContratacao,
                    Celular = funcionario.Celular,
                    EmpresaId = funcionario.EmpresaId,
                    Pessoa = funcionario.Pessoa,
                    PessoaId = pessoaId
                };

                _context.Funcionarios.Add(novoFuncionario);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetFuncionario), new { id = novoFuncionario.Id }, novoFuncionario);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }
    }
}
