using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.Entities
{
    public class Trainer:GymUser
    {
        public DateTime HireDate { get; set; } = default!;
        public Specialities Specialities { get; set; }=default!;


        #region Relations

        public ICollection<Session> TrainerSession { get; set; } = new HashSet<Session>();
        #endregion
    }
}
