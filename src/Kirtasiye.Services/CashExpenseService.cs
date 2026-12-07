using Dapper;
using Kirtasiye.Core.Enums;
using Kirtasiye.Core.Exceptions;
using Kirtasiye.Core.Interfaces;

namespace Kirtasiye.Services;

public sealed class CashExpenseService : ICashExpenseService
{
    private const string InsertCashTransactionSql = """
        INSERT INTO CashTransactions (TransactionDate, TransactionType, PaymentType, Amount, ReferenceSaleId, Description)
        VALUES (@TransactionDate, @TransactionType, @PaymentType, @Amount, @ReferenceSaleId, @Description);
        """;

    private readonly IDbConnectionFactory _connectionFactory;

    public CashExpenseService(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task AddExpenseAsync(decimal amount, string description, PaymentType paymentType = PaymentType.Cash)
    {
        if (amount <= 0m)
        {
            throw new BusinessException("Masraf tutarı 0'dan büyük olmalıdır.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new BusinessException("Masraf açıklaması boş bırakılamaz.");
        }

        if (!Enum.IsDefined(paymentType))
        {
            throw new BusinessException("Geçersiz ödeme tipi seçildi.");
        }

        var roundedAmount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        if (roundedAmount <= 0m)
        {
            throw new BusinessException("Masraf tutarı 0'dan büyük olmalıdır.");
        }

        using var conn = _connectionFactory.CreateOpenConnection();
        await conn.ExecuteAsync(InsertCashTransactionSql, new
        {
            TransactionDate = DateTime.Now,
            TransactionType = CashTransactionType.ExpenseOut.ToString(),
            PaymentType = paymentType.ToString(),
            Amount = roundedAmount,
            ReferenceSaleId = (int?)null,
            Description = description.Trim()
        });
    }

    public async Task AddManualCashInAsync(decimal amount, string description)
    {
        if (amount <= 0m)
        {
            throw new BusinessException("Nakit giriş tutarı 0'dan büyük olmalıdır.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new BusinessException("Açıklama boş bırakılamaz.");
        }

        var roundedAmount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        if (roundedAmount <= 0m)
        {
            throw new BusinessException("Nakit giriş tutarı 0'dan büyük olmalıdır.");
        }

        using var conn = _connectionFactory.CreateOpenConnection();
        await conn.ExecuteAsync(InsertCashTransactionSql, new
        {
            TransactionDate = DateTime.Now,
            TransactionType = CashTransactionType.ManualIn.ToString(),
            PaymentType = PaymentType.Cash.ToString(),
            Amount = roundedAmount,
            ReferenceSaleId = (int?)null,
            Description = description.Trim()
        });
    }
}
