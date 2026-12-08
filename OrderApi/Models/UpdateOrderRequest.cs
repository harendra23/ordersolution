using System.ComponentModel.DataAnnotations;

namespace OrderApi.Models;

public class UpdateOrderRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
    public int Quantity { get; set; }
}
