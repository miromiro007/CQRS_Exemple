using CQRS_lib.CQRS.Queries;
using CQRS_lib.CQRS.Commands;
using CQRS_lib.Models;
using CQRS_lib.Repos.Base;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CQRS_lib.CQRS.Handlers;

namespace CQRS_Test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
         
        private readonly IUnitWork _unitWork;
        private readonly IMediator _mediator;
        public ItemsController(IUnitWork unitWork,IMediator mediator)
        {
            _unitWork = unitWork;
            _mediator = mediator;
        }

        [HttpGet]
        [Route("GetItems")]
        public async Task<IActionResult> GetItems()
        {
            /*var items = _unitWork.Items.GetAllAsync();
            return Task.FromResult<IActionResult>(Ok(items));*/
            var items = await _mediator.Send(new GetAllItemsQuery());
            return Ok(items);

        }
        [HttpGet]
        [Route("GetItemById/{id}")]
        public async Task<IActionResult> GetItemById(int id)
        {
            /*var item = await _unitWork.Items.GetBYIdAsync(id);
            if (item == null)
            {
                return NotFound();
            }*/
            var item = await _mediator.Send(new GetItemByIdQuery(id));
            if (item == null)
            {
                return NotFound();
            }
            return Ok(item);
        }
        [HttpPost]
        [Route("CreateItem")]
        public async Task<IActionResult> CreateItem([FromBody] Item item)
        {
            /*await _unitWork.Items.AddAsync(item);
            await _unitWork.CommitChangeAsync();
            return CreatedAtAction(nameof(GetItemById), new { id = item.Id }, item);*/
            var CreatedItem = await _mediator.Send(new InsertItemCommand(item));
            return Ok(CreatedItem);

        }

        [HttpPatch]
        [Route("UpdateItem/{id}")]
        public async Task<IActionResult> UpdateItem(int id, [FromBody] Item item)
        {
            if (item == null)
            {
                return BadRequest("Item data is required.");
            }

            var existingItem = await _unitWork.Items.GetBYIdAsync(id);
            if (existingItem == null)
            {
                return NotFound();
            }

            if (item.Name != null)
            {
                existingItem.Name = item.Name;
            }

            // If price is nullable in your model, use: if (item.price.HasValue)
            if (item.price != 0)
            {
                existingItem.price = item.price;
            }

            await _unitWork.Items.UpdateAsync(existingItem);
            await _unitWork.CommitChangeAsync();

            return Ok(new { existingItem, message = "updated" });
        }
        [HttpDelete]
        [Route("DeleteItem/{id}")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            /*var existingItem = await _unitWork.Items.GetBYIdAsync(id);
            if (existingItem == null)
            {
                return NotFound();
            }
            await _unitWork.Items.DeleteAsync(id);
            await _unitWork.CommitChangeAsync();
            return Ok(new { message = "deleted" });*/
            var item = await _mediator.Send(new GetItemByIdQuery(id));
            if (item == null)
            {
                return NotFound();
            }
            var ch = await _mediator.Send(new DeleteItemCommand(id));
            return Ok(ch);

        }
    }
}
