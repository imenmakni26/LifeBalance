using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LifeBalance.Models.Finance
{
    [Table("savings_contribution")]
    public class SavingsContribution
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; set; }

        public Guid SavingsGoalId { get; set; }

        public decimal Amount { get; set; }

        [Column(TypeName = "date")]
        public DateTime ContributionDate { get; set; }

        [MaxLength(200)]
        public string Note { get; set; }

        public Guid? TransactionId { get; set; }  

        [ForeignKey("SavingsGoalId")]
        public virtual SavingsGoal SavingsGoal { get; set; }

        [ForeignKey("TransactionId")]
        public virtual FinancialTransaction Transaction { get; set; }

        public SavingsContribution()
        {
            Id = Guid.NewGuid();
        }
    }
}