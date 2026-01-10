          
using Grpc.Net.Client;
using InsuranceGrpc;     
using Microsoft.AspNetCore.Mvc;

namespace Insurance.Controllers
{
    public class CustomerGrpcController : Controller
    {
        private readonly CustomerService.CustomerServiceClient _client;

        public CustomerGrpcController()
        {
            var channel = GrpcChannel.ForAddress("https://localhost:7155");
            _client = new CustomerService.CustomerServiceClient(channel);
        }

        public IActionResult Index()
        {
            var list = _client.GetAll(new Empty());
            return View(list);
        }

        public IActionResult Create() => View(new Insurance.Models.Customer());

        [HttpPost]
        public IActionResult Create(Insurance.Models.Customer model)
        {
            if (!ModelState.IsValid) return View(model);

            _client.Insert(new InsuranceGrpc.Customer
            {
                CustomerId = model.CustomerID,
                FullName = model.FullName,
                Age = model.Age,
                Sex = model.Sex,
                Bmi = (double)model.Bmi,
                Children = model.Children,
                Smoker = model.Smoker,
                Region = model.Region
            });

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var c = _client.Get(new CustomerId { Id = id });
            return View(c);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int customerId)
        {
            _client.Delete(new CustomerId { Id = customerId });
            return RedirectToAction(nameof(Index));
        }
    }
}
