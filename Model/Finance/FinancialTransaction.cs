using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LifeBalance.Models.Finance
{
    [Table("financial_transaction")]
    public class FinancialTransaction
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; set; }

        public Guid FinancialAccountId { get; set; }

        public Guid CategoryId { get; set; }

        public TransactionType Type { get; set; }

        public decimal Amount { get; set; }

        [MaxLength(200)]
        public string Description { get; set; }

        [Column(TypeName = "date")]
        public DateTime TransactionDate { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey("FinancialAccountId")]
        public virtual FinancialAccount FinancialAccount { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        public FinancialTransaction()
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
        }
    }
}