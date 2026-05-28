using Microsoft.AspNetCore.Mvc;
using HW2.Models;
using HW2.DAL;

namespace HW2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GamesController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() => Ok(new DBservices().GetAllGames());

        [HttpPost]
        public IActionResult Post([FromBody] Game g) => Ok(new DBservices().InsertGame(g));

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Game g) => Ok(new DBservices().UpdateGame(id, g));

        [HttpDelete("{id}")]
        public IActionResult Delete(int id) => Ok(new DBservices().DeleteGame(id));

        [HttpGet("GetAllTags")]
        public IActionResult GetAllTags() => Ok(new DBservices().GetAllDistinctTags());

        [HttpGet("GetByTags")]
        public IActionResult GetByTags([FromQuery] string tags) => Ok(new DBservices().GetGamesByTags(tags));

        [HttpGet("GetRecommendedGames/{userId}")]
        public IActionResult GetRecommended(int userId) => Ok(new DBservices().GetRecommendedGames(userId));

        [HttpPost("{userId}/{gameId}")]
        public IActionResult AddToUser(int userId, int gameId) => Ok(new DBservices().AddGameToUserCollection(userId, gameId));

        [HttpDelete("{userId}/{gameId}")]
        public IActionResult DeleteFromUser(int userId, int gameId) => Ok(new DBservices().DeleteGameFromUser(userId, gameId));
    }
}