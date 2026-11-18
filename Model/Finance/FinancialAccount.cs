using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LifeBalance.Models.Finance
{
    [Table("financial_account")]
    public class FinancialAccount
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, MaxLength(30)]
        public string AccountType { get; set; }

        public decimal InitialBalance { get; set; }

        [Required, MaxLength(3)]
        public string Currency { get; set; }

        public bool IsArchived { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        public FinancialAccount()
        {
            Id = Guid.NewGuid();
            Currency = "TND";
        }
    }
}