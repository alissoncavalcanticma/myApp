using Microsoft.AspNetCore.Mvc;
using myAPP.Data;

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
	}
	
}

