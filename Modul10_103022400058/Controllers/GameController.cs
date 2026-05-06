using Microsoft.AspNetCore.Mvc;

namespace Modul10_103022400058.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : Controller
    {
        private static readonly List<Game> game = new List<Game>
        {
            new Game
            {
                id = 1,
                Nama = "Valorant",
                Developer = "Riot Games",
                TahunRilis = 2020,
                Genre = "FPS",
                Rating = 8.5,
                Platform = ["PC"],
                Mode = ["Multiplayer"],
                IsOnline = true,
                Harga = 0
            },
            new Game
            {
                id = 2,
                Nama = "GTA V",
                Developer = "Rockstar Games",
                TahunRilis = 2013,
                Genre = "Open World",
                Rating = 9.5,
                Platform = ["PC", "PS4", "PS5", "Xbox"],
                Mode = ["Singleplayer","Multiplayer"],
                IsOnline = true,
                Harga = 300000
            },
            new Game
            {
                id = 3,
                Nama = "The Witcher",
                Developer = "CD Projekt Red",
                TahunRilis = 2015,
                Genre = "RPG",
                Rating = 9.7,
                Platform = ["PC","PS4", "PS5", "Xbox","Switch"],
                Mode = ["Singleplayer"],
                IsOnline = false,
                Harga = 250000
            }
        };

        [HttpGet]
        public IEnumerable<Game> Get()
        {
            return game;
        }

        [HttpGet("{id}")]
        public Game Get(int id)
        {
            return game[id];
        }

        [HttpPost]
        public void Post([FromBody] Game gameBaru)
        {
            game.Add(gameBaru);
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, Game games)
        {
            var temp = game.FindIndex(g => g.id == id);
            if (temp == -1)
            {
                return NotFound();
            }
            game[temp] = games;
            return Ok(games);
        }

        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            game.RemoveAt(id);
        }

    }
}
