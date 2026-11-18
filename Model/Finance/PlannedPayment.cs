using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LifeBalance.Models.Finance
{
    [Table("planned_payment")]
    public class PlannedPayment
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public Guid CategoryId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        public decimal Amount { get; set; }

        [Column(TypeName = "date")]
        public DateTime DueDate { get; set; }

        public PaymentStatus Status { get; set; }

        public Guid? TransactionId { get; set; }  

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        [ForeignKey("TransactionId")]
        public virtual FinancialTransaction Transaction { get; set; }

        public PlannedPayment()
        {
            Id = Guid.NewGuid();
            Status = PaymentStatus.Planned;
        }
    }
}