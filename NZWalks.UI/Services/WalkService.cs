using NZWalkUI.Models;

namespace NZWalkUI.Services
{
    public class WalkService
    {
        private List<Walk> walks = new List<Walk>();

        public WalkService()
        {
            // Sample data
            walks.Add(new Walk { Id = 1, Name = "Milford Track", Difficulty = "Hard", LengthKm = 53.5, Date = DateTime.Now });
            walks.Add(new Walk { Id = 2, Name = "Tongariro Crossing", Difficulty = "Medium", LengthKm = 19.4, Date = DateTime.Now });
        }

        public List<Walk> GetAllWalks()
        {
            return walks;
        }

        public void AddWalk(Walk walk)
        {
            walk.Id = walks.Count + 1;
            walks.Add(walk);
        }

        public void UpdateWalk(Walk walk)
        {
            var existing = walks.FirstOrDefault(w => w.Id == walk.Id);
            if (existing != null)
            {
                existing.Name = walk.Name;
                existing.Difficulty = walk.Difficulty;
                existing.LengthKm = walk.LengthKm;
                existing.Date = walk.Date;
            }
        }

        public void DeleteWalk(int id)
        {
            var walk = walks.FirstOrDefault(w => w.Id == id);
            if (walk != null)
                walks.Remove(walk);
        }
    }
}
