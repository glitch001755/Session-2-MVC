using GymManagment.Contexts;
using GymManagment.Entites;
using GymManagment.Repositories.Interfaces;

namespace GymManagment.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        public TrainerRepository(GymDbContext dbContext) : base(dbContext)
        {
        }
    }
}