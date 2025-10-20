using System.ComponentModel.DataAnnotations;

namespace LoanService.Dto;

public class CreateLoanDto
{
    [Required(ErrorMessage = "Номер заявки обязателен")]
    public string Number { get; set; }
    
    [Range(0.01, double.MaxValue, ErrorMessage = "Сумма займа должна быть больше 0.")]
    public decimal Amount { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Срок займа должен быть больше 0.")]
    public int TermValue { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Процентная ставка должена быть больше 0.")]
    public decimal InterestRate { get; set; }
}