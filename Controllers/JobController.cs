using Hangfire;
using Microsoft.AspNetCore.Mvc;

namespace HangfireDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobController : ControllerBase
    {
        private readonly IBackgroundJobClient _backgroundJobs;

        public JobController(IBackgroundJobClient backgroundJobs)
        {
            _backgroundJobs = backgroundJobs;
        }
        [HttpPost("test")]
        public IActionResult CreateJob()
        {
            var jobId = _backgroundJobs.Schedule(() =>
                Console.WriteLine($"[{DateTime.Now}] Salom Hangfire! 5 sekund o'tdi."),
                TimeSpan.FromSeconds(5)
            );

            return Ok(new
            {
                jobId,
                message = "Job 5 sekunddan keyin ishga tushadi",
                willExecuteAt = DateTime.Now.AddSeconds(5)
            });
        }
        [HttpPost("start-loop")]
        public IActionResult StartRecurringJob(int intervalsekund = 10)
        {
            RecurringJob.AddOrUpdate(
                "salom-job",
                () => Console.WriteLine($"[{DateTime.Now}] Salom Hangfire! har 5 sekundda!"),
                $"*/{intervalsekund} * * * * *"
            );

            return Ok("Recurring job ishga tushdi (har 5 sekundda yozadi)");
        }

    }
}
