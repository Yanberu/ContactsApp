using Microsoft.AspNetCore.Mvc;

namespace ContactsApp.Controllers
{
    
    public class ContactsController : Controller
    {
        private readonly ILogger<ContactsController> _logger;

        public ContactsController(ILogger<ContactsController> logger)
        {
            _logger = logger;
        }
        // GET: /Contacts (страница)
        public IActionResult Index()
        {
            return View();
        }
    }
}