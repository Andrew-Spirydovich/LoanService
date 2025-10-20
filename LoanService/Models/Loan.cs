using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace LoanService.Models;

public enum LoanStatus
{
    Published,
    Unpublished
}

[Index(nameof(Number), IsUnique = true)]
public class Loan
{
    [Key] 
    public int Id { get; set; }
    
    [Required]
    public LoanStatus Status { get; set; }
    
    [Required(ErrorMessage = "Номер заявки обязателен")]
    public string Number { get; set; }
    
    [Range(0.01, double.MaxValue, ErrorMessage = "Сумма займа должна быть больше 0.")]
    public decimal Amount { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "Срок займа должен быть больше 0.")]
    public int TermValue { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Процентная ставка должена быть больше 0.")]
    public decimal InterestValue { get; set; }
    
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset ModifiedAt { get; set; } = DateTimeOffset.UtcNow; 
}