using System.ComponentModel.DataAnnotations;

namespace spendapp.Models
{
    public class Expence
    {
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public decimal Value { get; set; }

        [Required]
        public string Description { get; set; }
        // Note: 'Action' removed per request
    }
}
