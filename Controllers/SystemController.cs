using FinancialLedger.Api.Data;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace FinancialLedger.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SystemController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        // Dependency Injection: .NET automatically hands this controller the database bridge we built in Program.cs
        public SystemController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("health")]
        public async Task<IActionResult> CheckHealth()
        {
            // This physically pings your Docker container to verify the connection string works
            bool isDbConnected = await _context.Database.CanConnectAsync();

            if (isDbConnected)
            {
                return Ok(new
                {
                    status = "Healthy",
                    database = "Connected securely to PostgreSQL in Docker",
                    timestamp = System.DateTime.UtcNow
                });
            }

            // HTTP 500: Internal Server Error
            return StatusCode(500, new
            {
                status = "Critical Failure",
                database = "Disconnected from PostgreSQL"
            });
        }
    }
}