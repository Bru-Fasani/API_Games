using CRUD.Entities;

namespace CRUD.Repository
{
    public class GamesRepository
    {
        private static List<Games> _games = new List<Games>();
        private static int _nextId = 1;

        public List<Games> GetAll()
        {
            return _games;
        }

        public Games GetById(int ID)
        {
            return _games.FirstOrDefault(g => g.ID == ID);
        }

        public Games RegisterNewGame(Games game)
        {
            game.ID = _nextId++;
            _games.Add(game);
            return game;
        }

        public Games UpdateGame(int ID, Games gameupdate)
        {
            var game = GetById(ID);
            game.Name = gameupdate.Name;
            game.Producer = gameupdate.Producer;
            game.Genre = gameupdate.Genre;
            game.Description = gameupdate.Description;

            return game;
        }

        public bool DeleteGame(int ID)
        {
            var game = GetById(ID);

            return _games.Remove(game);
        }


    }
}
