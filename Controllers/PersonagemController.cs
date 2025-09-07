using Microsoft.AspNetCore.Mvc;
using myAPP.Data;
using myAPP.Models;

namespace myAPP.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class PersonagemController : ControllerBase
	{
		private readonly AppDBContext _appDbContext;

		public PersonagemController(AppDBContext appDBContext)
		{
			_appDbContext = appDBContext;
		}

		[HttpPost]
		[Route("save")]
		//usando async por ter dependência de conexão com banco de dados
		public async Task<IActionResult> AddPersonagem(Personagem personagem)
		{
			//_appDbContext.Add(personagem);
			_appDbContext.personagem.Add(personagem);
			await _appDbContext.SaveChangesAsync();

			return Ok(personagem);
		}

		[HttpGet]
		[Route("get")]
		public async Task<IActionResult> GetPersonagem([FromQuery] int id)
		{
			return Ok(await _appDbContext.personagem.FindAsync(id));
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdatePersonagem([FromBody] Personagem personagem, int id)
		{
			Personagem? p = await _appDbContext.personagem.FindAsync(id);
			if (p == null)
			{
				return NotFound();
			}

			p.Nome = personagem.Nome ?? p.Nome;
			p.Tipo = personagem.Tipo ?? p.Tipo;

			_appDbContext.personagem.Update(p);
			await _appDbContext.SaveChangesAsync();
			return Ok(p);
		}
	}
	
}

