using System.ComponentModel.DataAnnotations;
using LoanService.Models;

namespace LoanService.Dto;

public class LoanDto
{
    public LoanStatus Status { get; set; }
    public string Number { get; set; }
    public decimal Amount { get; set; }
    public int TermValue { get; set; }
    public decimal InterestValue { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset ModifiedAt { get; set; } 
}