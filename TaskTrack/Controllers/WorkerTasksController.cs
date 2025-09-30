using Microsoft.AspNetCore.Mvc;
using TaskTrack.Models;
using TaskTrack.Interfaces;

namespace TaskTrack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkerTasksController : ControllerBase
    {
        protected IWorkerTaskGateway Gateway { get; }

        public WorkerTasksController(IWorkerTaskGateway workerTaskGateway)
        {
            Gateway = workerTaskGateway;
        }

        // GET: api/WorkerTasks
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkerTask>>> GetWorkerTasks()
        {
            var tasks = await Gateway.GetWorkerTaskList();
            return Ok(tasks);
        }

        // GET: api/WorkerTasks/5
        [HttpGet("{id}")]
        public async Task<ActionResult<WorkerTask>> GetWorkerTask(int id)
        {
            var workerTask = await Gateway.GetWorkerTaskById(id);

            if (workerTask == null)
            {
                return NotFound();
            }

            return workerTask;
        }

        // PUT: api/WorkerTasks/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutWorkerTask(WorkerTask workerTask, int id)
        {
            if (id != workerTask.Id)
            {
                return BadRequest();
            }

            if(!await Gateway.UpdateWorkerTask(workerTask, id))
            {
                return NotFound();
            }

            return NoContent();
        }

        // POST: api/WorkerTasks
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<WorkerTask>> PostWorkerTask(WorkerTask workerTask)
        {
            var newWorkerTask = await Gateway.AddWorkerTask(workerTask);
            return CreatedAtAction(nameof(GetWorkerTask), new { id = newWorkerTask.Id }, newWorkerTask);
        }

        // DELETE: api/WorkerTasks/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkerTask(int id)
        {
            if (!await Gateway.DeleteWorkerTask(id))
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
