using Core.KitchenServices;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace EnterpriseManagement.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class KitchenController: Controller
    {
        private readonly KitchenService _service;

        public KitchenController(KitchenService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult Cook()
        {
            Recipe recipe = new Recipe()
            {
                Name = "ماکارونی",
                Ingredients = new List<string>()
                {
                    "سیب زمینی",
                    "چرخ کرده",
                    "پاستا",
                    "قارچ"
                },
                Steps = new List<string>()
                {
                    "washing",
                    "cooking"
                }
            };
            _service.PrepareDish(recipe);

            return Ok();
        }
    }
}
