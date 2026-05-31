using AIBlog.WebApi.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AIBlog.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly BlogAIContext _context;

        public ProductsController(BlogAIContext context)
        {
            _context = context;
        }





    }
}
