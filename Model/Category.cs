using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LifeBalance.Models
{
    public enum CategoryType
    {
        Income = 0,
        Expense = 1,
        Task = 2
    }

    [Table("category")]
    public class Category
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        public CategoryType CategoryType { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        public Category()
        {
            Id = Guid.NewGuid();
        }
    }
}