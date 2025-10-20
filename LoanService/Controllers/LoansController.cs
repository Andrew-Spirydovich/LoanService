using LoanService.Data;
using LoanService.Dto;
using LoanService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoanService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private readonly LoanDbContext _context;
    private readonly ILogger<LoansController> _logger;
    
    public LoansController(LoanDbContext context, ILogger<LoansController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Получает список всех заявок с возможностью фильтрации.
    /// </summary>
    /// <remarks>
    /// Можно фильтровать по статусу, сумме и сроку займа.
    /// 
    /// Пример запроса:
    /// 
    /// `GET /api/loans?status=Published&amp;minAmount=1000&amp;maxTerm=30`
    /// 
    /// </remarks>
    /// <param name="status">Статус заявки: Published (0) или Unpublished (1).</param>
    /// <param name="minAmount">Минимальная сумма займа.</param>
    /// <param name="maxAmount">Максимальная сумма займа.</param>
    /// <param name="minTerm">Минимальный срок займа (в днях).</param>
    /// <param name="maxTerm">Максимальный срок займа (в днях).</param>
    /// <returns>Список заявок, соответствующих заданным фильтрам.</returns>
    /// <response code="200">Возвращает список заявок</response>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] LoanStatus? status,
        [FromQuery] decimal? minAmount,
        [FromQuery] decimal? maxAmount,
        [FromQuery] int? minTerm,
        [FromQuery] int? maxTerm
        )
    {
        _logger.LogInformation($"GET: Статус:{status} " +
                               $"Диапазон cуммы:{minAmount}-{maxAmount} " +
                               $"Диапазон срока:{minTerm}-{maxTerm}");
        
        var query = _context.Loans.AsNoTracking();
        
        if (status.HasValue)
            query = query.Where(l => l.Status == status.Value);

        if (minAmount.HasValue)
            query = query.Where(l => l.Amount >= minAmount.Value);

        if (maxAmount.HasValue)
            query = query.Where(l => l.Amount <= maxAmount.Value);

        if (minTerm.HasValue)
            query = query.Where(l => l.TermValue >= minTerm.Value);

        if (maxTerm.HasValue)
            query = query.Where(l => l.TermValue <= maxTerm.Value);
        
        
        var loans = await query
            .Select(loan => new LoanDto
            {
                Status = loan.Status,
                Number = loan.Number,
                Amount = loan.Amount,
                TermValue = loan.TermValue,
                InterestValue = loan.InterestValue,
                CreatedAt = loan.CreatedAt,
                ModifiedAt = loan.ModifiedAt
            })
            .ToListAsync();
        
        return Ok(loans);
    }

    /// <summary>
    /// Создаёт новую заявку на займ.
    /// </summary>
    /// <remarks>
    /// Пример запроса:
    /// 
    /// ```json
    /// {
    ///   "number": "LOAN-1234abcd",
    ///   "amount": 50000,
    ///   "termValue": 30,
    ///   "interestRate": 12.5
    /// }
    /// ```
    /// 
    /// Заявка по умолчанию создаётся со статусом <b>Published</b>.
    /// </remarks>
    /// <param name="createdDto">Данные новой заявки.</param>
    /// <returns>Созданная заявка с присвоенным временем создания и изменением статуса.</returns>
    /// <response code="201">Заявка успешно создана.</response>
    /// <response code="400">Некорректные данные или отсутствует обязательное поле.</response>
    /// <response code="409">Заявка с таким номером уже существует.</response>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLoanDto createdDto)
    {
        _logger.LogInformation($"POST: {createdDto}");
        
        if(!ModelState.IsValid)
            return BadRequest(ModelState);
        
        if (await _context.Loans.AnyAsync(l => l.Number == createdDto.Number))
            return Conflict($"Заявка с номером {createdDto.Number} уже существует.");
        
        var loan = new Loan()
        {
            Status = LoanStatus.Published,
            Number = createdDto.Number,
            Amount = createdDto.Amount,
            TermValue = createdDto.TermValue,
            InterestValue = createdDto.InterestRate,
            CreatedAt = DateTime.UtcNow,
            ModifiedAt = DateTime.UtcNow
        };
        
        _context.Loans.Add(loan);
        await _context.SaveChangesAsync();

        var resultDto = new LoanDto
        {
            Number = loan.Number,
            Amount = loan.Amount,
            TermValue = loan.TermValue,
            InterestValue = loan.InterestValue,
            Status = loan.Status,
            CreatedAt = loan.CreatedAt,
            ModifiedAt = loan.ModifiedAt
        };
        
        return CreatedAtAction(nameof(GetAll), new { number = loan.Number }, resultDto);
    }
    
    /// <summary>
    /// Переключает статус заявки между Published и Unpublished.
    /// </summary>
    /// <remarks>
    /// Используется для снятия заявки с публикации или повторного возврата.
    /// 
    /// Пример запроса:
    /// 
    /// `PATCH /api/loans/LOAN-1234abcd/toggle-status`
    /// 
    /// Пример ответа:
    /// ```json
    /// {
    ///   "number": "LOAN-1234abcd",
    ///   "amount": 50000,
    ///   "termValue": 30,
    ///   "interestValue": 12.5,
    ///   "status": "Unpublished",
    ///   "createdAt": "2025-10-19T18:30:00Z",
    ///   "modifiedAt": "2025-10-19T20:00:00Z"
    /// }
    /// ```
    /// </remarks>
    /// <param name="number">Уникальный номер заявки (например, LOAN-1234abcd).</param>
    /// <returns>Обновлённая заявка с изменённым статусом.</returns>
    /// <response code="200">Статус успешно изменён.</response>
    /// <response code="404">Заявка с указанным номером не найдена.</response>
    [HttpPatch("{number}/toggle-status")]
    public async Task<IActionResult> ToggleStatus(string number)
    {
        var loan = await _context.Loans
            .FirstOrDefaultAsync(loan => loan.Number == number);

        if (loan == null)
            return NotFound($"Заявка с номером {number} не найдена.");
        
        loan.Status = loan.Status == LoanStatus.Published
            ? LoanStatus.Unpublished
            : LoanStatus.Published;

        loan.ModifiedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var resultDto = new LoanDto
        {
            Number = loan.Number,
            Amount = loan.Amount,
            TermValue = loan.TermValue,
            InterestValue = loan.InterestValue,
            Status = loan.Status,
            CreatedAt = loan.CreatedAt,
            ModifiedAt = loan.ModifiedAt
        };

        return Ok(resultDto);
    }
}