using Enquiery.api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Enquiery.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceMasterController : ControllerBase
    {
        private readonly EnquiryDbContext _context;

        public ServiceMasterController(EnquiryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public List<Services> GetAllServices()
        {
            var services = _context.Services.ToList();
            return services;
        }
    }
}
