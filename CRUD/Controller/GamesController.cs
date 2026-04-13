using CRUD.Entities;
using CRUD.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CRUD.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class GamesController : ControllerBase
    {
        private GamesRepository _repository;

        public GamesController()
        {
            _repository = new GamesRepository();
        }

        [HttpGet("Get all games")]
        public ActionResult<List<Games>> GetAll()
        {
            var games = _repository.GetAll();
            return Ok(games);
        }


        [HttpGet("Get Games by Id")]
            public ActionResult GetById(int ID)
            {
               var games = _repository.GetById(ID);
                
                return Ok(games);
            }
    
            [HttpPost("Register a new game")]
            public ActionResult<Games> CreateGame([FromBody] Games game)
            {
               if(string.IsNullOrEmpty(game.Name) || string.IsNullOrEmpty(game.Producer) || string.IsNullOrEmpty(game.Genre) || string.IsNullOrEmpty(game.Description))
                    return BadRequest("All fields are required.");
                  
                var NewGame = _repository.RegisterNewGame(game);

                return CreatedAtAction(nameof(GetById), new { ID = NewGame.ID }, NewGame);
            }
    
            [HttpPut("Update a game")]
            public ActionResult<Games> UpdateGame(int Id, [FromBody] Games games)
            {
                if(Id != games.ID)
                    return BadRequest("ID in the URL does not match ID in the body.");

                if(string.IsNullOrEmpty(games.Name) || string.IsNullOrEmpty(games.Producer) || string.IsNullOrEmpty(games.Genre) || string.IsNullOrEmpty(games.Description))
                    return BadRequest("All fields are required.");

               var updatedGame = _repository.UpdateGame(Id, games);
                
                if (updatedGame == null)
                    return NotFound($"Game with ID {Id} not found.");

                return Ok(updatedGame);

            }
    
            [HttpDelete("Delete a game")]
            public ActionResult Delete(int Id)
            {
               var games = _repository.GetById(Id);
                
                if (games == null)
                    return NotFound($"Game with ID {Id} not found.");

                _repository.DeleteGame(Id);

                  return NoContent();

            }
    }
}
