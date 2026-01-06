using Microsoft.AspNetCore.Mvc;
using Insurance.Models;
using Insurance.Services;

namespace Insurance.Controllers
{
    public class ChargesPredictionController : Controller
    {
        private readonly IChargesPredictionService _service;

        public ChargesPredictionController(IChargesPredictionService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new ChargesPredictionViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Index(ChargesPredictionViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            model.PredictedCharges = await _service.PredictAsync(model);
            return View(model);
        }
    }
}
