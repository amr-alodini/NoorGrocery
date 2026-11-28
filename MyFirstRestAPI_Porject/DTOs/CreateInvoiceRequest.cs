using System.ComponentModel.DataAnnotations;

namespace NoorGrocery.Api.DTOs;

public class CreateInvoiceRequest
{
    [Required(ErrorMessage = "Customer name is required.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Customer name must be between 2 and 150 characters.")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Invoice items are required.")]
    [MinLength(1, ErrorMessage = "Invoice must contain at least one item.")]
    public List<CreateInvoiceItemRequest> Items { get; set; } = new();
}

public class CreateInvoiceItemRequest
{
    [Required(ErrorMessage = "Item name is required.")]
    [StringLength(150, MinimumLength = 1, ErrorMessage = "Item name must be between 1 and 150 characters.")]
    public string ItemName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(1, 100000, ErrorMessage = "Quantity must be a whole number greater than zero.")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Unit price is required.")]
    [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "Unit price must be greater than zero.")]
    public decimal UnitPrice { get; set; }
}