using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LifeBalance.Models.Finance
{
    [Table("savings_goal")]
    public class SavingsGoal
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(300)]
        public string Description { get; set; }

        public decimal TargetAmount { get; set; }

        [Column(TypeName = "date")]
        public DateTime? Deadline { get; set; }

        public DateTime CreatedAt { get; set; }

        [MaxLength(15)]
        public string Status { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        public virtual ICollection<SavingsContribution> Contributions { get; set; }

        public SavingsGoal()
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
            Status = "Active";
            Contributions = new List<SavingsContribution>();
        }
    }
}