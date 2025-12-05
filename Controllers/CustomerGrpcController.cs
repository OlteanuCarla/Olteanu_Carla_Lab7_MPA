using Grpc.Net.Client;
using GrpcCustomersService;
using Olteanu_Carla_Antonia_Lab2_MPA.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Channels;

namespace Olteanu_Carla_Antonia_Lab2_MPA.Controllers
{
    public class CustomersGrpcController : Controller
    {
        private readonly GrpcChannel channel;
        public CustomersGrpcController()
        {
//a se modifica portul corespunzator (vezi in proiectul GrpcCustomerService> Properties->launchSettings.json) 
   channel = GrpcChannel.ForAddress("https://localhost:7106");
        }
        [HttpGet]
        public IActionResult Index()
        {
            var client = new CustomerService.CustomerServiceClient(channel);


            CustomerList cust = client.GetAll(new Empty());

            return View(cust);

        }


        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(GrpcCustomersService.Customer customer)
        {
            if (ModelState.IsValid)
            {
                var client = new
            CustomerService.CustomerServiceClient(channel);
                var createdCustomer = client.Insert(customer);

                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var client = new CustomerService.CustomerServiceClient(channel);
            GrpcCustomersService.Customer customer = client.Get(new CustomerId() { Id = (int)id });

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var client = new CustomerService.CustomerServiceClient(channel);
            Empty response = client.Delete(new CustomerId()
            {
                Id = id
            });

            return RedirectToAction(nameof(Index));
        }
    }
}
