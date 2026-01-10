using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Collections.Generic;
using AdapostAnimale.web.Data;
using AdapostAnimale.web.Models;

namespace AdapostAnimale.web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DateController : ControllerBase
    {
        
        private readonly AdapostAnimalewebContext _context;

        public DateController(AdapostAnimalewebContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAnimale()
        {
            
            var lista = _context.Animal.ToList();

        
            if (lista == null)
            {
                return NotFound("Nu s-au găsit date.");
            }

            return Ok(lista);
        }
    }
}