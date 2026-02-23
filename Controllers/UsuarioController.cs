using apiUsuarios.data;
using apiUsuarios.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using apiUsuarios.Services;

namespace apiUsuarios.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsuarioController: ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public UsuarioController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        //HttpGet é uma anotation que indica que  o método GetAllAsync será acionado quando // uma solucitação HTTP GET for feita para a rota "Usuario/GetAll"
        [HttpGet("getall")]

        //Sufixo Async - Boa prática .Net

        //IAction é um tipo de retorno que representa o resultado de uma ação em um contorlador.
        // 
        public async Task<IActionResult> GetAllAsync() {

            List<Usuario> userList = await _appDbContext.Usuarios.ToListAsync();

            return Ok(userList);

            
        }

        //HttpPost é uma annotation que indica uqe o método 
        [HttpPost("create")]
        public async Task<IActionResult> CreateUserAsync([FromBody] CreateUserDTO dadosUsuario
            ) {

            if (!ModelState.IsValid)
            {
                return BadRequest("Dados Inválidos");
            }

            string senhaCriptografada = CryptoService.EncryptPassword(dadosUsuario.Senha);

            //Criando um novo objeto Usuaurio com os dados recebidos no corpo  da solicitação.
            Usuario usuarioSalvar = new Usuario
            {
                Nome = dadosUsuario.Nome,
                Email = dadosUsuario.Email,
                Senha = senhaCriptografada,
                CPF = dadosUsuario.CPF,
            };

            _appDbContext.Usuarios.Add(usuarioSalvar);
            int result = await _appDbContext.SaveChangesAsync();

            if (result > 0)
            {
                return Ok("Usuario criado com sucesso");
            }

            return BadRequest("Erro ao criar usuário");
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginDTO dadosLogin)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Dados de login invalidos");
            }
            Usuario? usuarioEncontrado = await _appDbContext.Usuarios.FirstOrDefaultAsync(usuario => usuario.Email == dadosLogin.Email);
            
            //Verificado se umn usuario com o email fornecido foi encontrado no banco de dados.
            if (usuarioEncontrado == null)
            {
                return NotFound("Usuario não encontrado");
            }
            //Verificando se a senha fornecida corresponde á senha do usuario encontrado no banco.
            if (CryptoService.VerifyPassword(dadosLogin.Senha, usuarioEncontrado.Senha))
            {
                return Ok("Login realizado");
            }
            return Unauthorized("Dados de login incorretos");
        }
    }
}
