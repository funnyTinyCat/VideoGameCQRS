using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VideoGameCQRS.Data;
using VideoGameCQRS.Features.Players.CreatePlayer;
using VideoGameCQRS.Features.Players.GetPlayerById;
using VideoGameCQRS.Models;

namespace VideoGameCQRS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayersController : ControllerBase
    {
        
        private readonly ISender _sender;
        public PlayersController(ISender sender)
        {
            
            _sender = sender;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPlayerById(int id)
        {
            var player = await _sender.Send(new GetPlayerByIdQuery(id));
            
            if (player == null)
                return NotFound();

            return Ok(player);
        }

        [HttpPost]
        public async Task<ActionResult<int>> CreatePlayer(CreatePlayerCommand command)
        {
            var playerId = await _sender.Send(command);

            return Ok(playerId);   
        }


    }
}
