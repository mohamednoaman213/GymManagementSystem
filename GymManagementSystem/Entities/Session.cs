using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagementSystem.Entities
{
    public class Session:BaseEntity
    {
        public int Capacity { get; set; }
        public string Description { get; set; } = default!;
        public DateTime StartDate { get; set; } 
        public DateTime EndDate { get; set; }


        #region Relations
        public Trainer Trainer { get; set; }
        [InverseProperty(nameof(Trainer.TrainerSession))]
        public int TrainerId { get; set; }

        #endregion
    }
}
