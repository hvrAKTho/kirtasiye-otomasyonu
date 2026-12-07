using System.Globalization;
using System.Text;
using Kirtasiye.Core.DTOs;
using Kirtasiye.Core.Entities;
using Kirtasiye.Core.Enums;
using Kirtasiye.Core.Exceptions;
using Kirtasiye.Core.Interfaces;

namespace Kirtasiye.UI.Forms;

public partial class DailyReportForm : Form
{
    private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");
    private static readonly Color NetCashPositiveBackColor = Color.FromArgb(6, 95, 70);
    private static readonly Color NetCashNegativeBackColor = Color.FromArgb(153, 27, 27);
    private static readonly Color ExpenseRowTextColor = Color.FromArgb(185, 28, 28);
    private static readonly Color RefundRowTextColor = Color.FromArgb(180, 83, 9);
    private static readonly Color ManualInRowTextColor = Color.FromArgb(6, 95, 70);

    private readonly ICashReportService _cashReportService;
    private readonly ICashExpenseService _cashExpenseService;

    private DailyCashReport? _currentReport;
    private IReadOnlyList<CashTransaction> _currentTransactions = [];
    private bool _isInitializing = true;
    private int _loadVersion;

    public DailyReportForm(
        ICashReportService cashReportService,
        ICashExpenseService cashExpenseService)
    {
        _cashReportService = cashReportService ?? throw new ArgumentNullException(nameof(cashReportService));
        _cashExpenseService = cashExpenseService ?? throw new ArgumentNullException(nameof(cashExpenseService));

        InitializeComponent();

        Load += DailyReportForm_Load;
        dtpReportDate.ValueChanged += DtpReportDate_ValueChanged;
        btnRefresh.Click += BtnRefresh_Click;
        btnExportCsv.Click += BtnExportCsv_Click;
        cmbTransactionType.SelectedIndexChanged += CmbTransactionType_SelectedIndexChanged;
        btnSaveTransaction.Click += BtnSaveTransaction_Click;
        txtDescription.KeyDown += TxtDescription_KeyDown;
        dgvTransactions.DataError += DgvTransactions_DataError;
        dgvTransactions.RowPrePaint += DgvTransactions_RowPrePaint;
    }

    private async void DailyReportForm_Load(object? sender, EventArgs e)
    {
        _isInitializing = true;
        try
        {
            dtpReportDate.Value = DateTime.Today;
            InitializeCashActionInputs();
        }
        finally
        {
            _isInitializing = false;
        }

        await LoadReportAsync();
    }

    private void InitializeCashActionInputs()
    {
        List<TransactionKindItem> transactionKinds =
        [
            new(CashTransactionType.ExpenseOut, "Masraf / Kasa Çıkışı"),
            new(CashTransactionType.ManualIn, "Kasa Nakit Girişi / Açılış")
        ];

        cmbTransactionType.DisplayMember = nameof(TransactionKindItem.DisplayText);
        cmbTransactionType.ValueMember = nameof(TransactionKindItem.Type);
        cmbTransactionType.DataSource = transactionKinds;
        cmbTransactionType.SelectedIndex = 0;

        List<PaymentTypeItem> paymentTypes =
        [
            new(PaymentType.Cash, "Nakit"),
            new(PaymentType.Card, "Kart")
        ];

        cmbPaymentType.DisplayMember = nameof(PaymentTypeItem.DisplayText);
        cmbPaymentType.ValueMember = nameof(PaymentTypeItem.Type);
        cmbPaymentType.DataSource = paymentTypes;
        cmbPaymentType.SelectedIndex = 0;

        UpdatePaymentTypeState();
    }

    private async void DtpReportDate_ValueChanged(object? sender, EventArgs e)
    {
        if (_isInitializing)
        {
            return;
        }

        await LoadReportAsync();
    }

    private async void BtnRefresh_Click(object? sender, EventArgs e)
    {
        await LoadReportAsync();
    }

    private void CmbTransactionType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdatePaymentTypeState();
    }

    private void UpdatePaymentTypeState()
    {
        var selectedKind = (cmbTransactionType.SelectedItem as TransactionKindItem)?.Type
            ?? CashTransactionType.ExpenseOut;

        if (selectedKind == CashTransactionType.ManualIn)
        {
            if (cmbPaymentType.Items.Count > 0)
            {
                cmbPaymentType.SelectedIndex = 0;
            }

            cmbPaymentType.Enabled = false;
        }
        else
        {
            cmbPaymentType.Enabled = true;
        }
    }

    private async Task LoadReportAsync()
    {
        var currentVersion = Interlocked.Increment(ref _loadVersion);
        var selectedDate = dtpReportDate.Value.Date;

        try
        {
            var report = await _cashReportService.GetDailyReportAsync(selectedDate);
            var transactions = await _cashReportService.GetDailyTransactionsAsync(selectedDate);

            if (currentVersion != _loadVersion || IsDisposed)
            {
                return;
            }

            _currentReport = report;
            _currentTransactions = transactions;

            UpdateSummaryCards(report);
            BindTransactionsGrid(report.ReportDate, transactions);
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                MessageBox.Show(
                    this,
                    $"Günlük kasa raporu yüklenirken hata oluştu: {ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }

    private void UpdateSummaryCards(DailyCashReport report)
    {
        lblCardCashSalesValue.Text = FormatCurrency(report.CashSalesTotal);
        lblCardCardSalesValue.Text = FormatCurrency(report.CardSalesTotal);
        lblCardRefundsValue.Text = FormatCurrency(report.RefundsTotal);
        lblCardExpensesValue.Text = FormatCurrency(report.ExpensesTotal);
        lblCardNetCashValue.Text = FormatCurrency(report.NetCashInDrawer);
        pnlCardNetCash.BackColor = report.NetCashInDrawer < 0m
            ? NetCashNegativeBackColor
            : NetCashPositiveBackColor;
        lblCardGrandTotalValue.Text = FormatCurrency(report.GrandTotalRevenue);
        lblReceiptCount.Text = $"Fiş Sayısı: {report.TotalSaleCount}";
    }

    private void BindTransactionsGrid(DateTime reportDate, IReadOnlyList<CashTransaction> transactions)
    {
        var rows = transactions
            .Select(tx => new CashTransactionRow(
                tx.TransactionDate.ToString("HH:mm:ss", TrCulture),
                FormatTransactionType(tx.TransactionType),
                FormatPaymentType(tx.PaymentType),
                tx.Amount,
                tx.Description ?? string.Empty,
                tx.TransactionType))
            .ToList();

        dgvTransactions.DataSource = rows;
        lblGridSummary.Text = $"{reportDate:dd.MM.yyyy} tarihinde toplam {rows.Count} kasa hareketi listeleniyor.";
    }

    private async void BtnSaveTransaction_Click(object? sender, EventArgs e)
    {
        await SaveCashMovementAsync();
    }

    private async void TxtDescription_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            await SaveCashMovementAsync();
        }
    }

    private async Task SaveCashMovementAsync()
    {
        var selectedKind = (cmbTransactionType.SelectedItem as TransactionKindItem)?.Type
            ?? CashTransactionType.ExpenseOut;
        var selectedPaymentType = (cmbPaymentType.SelectedItem as PaymentTypeItem)?.Type
            ?? PaymentType.Cash;
        var amount = nudAmount.Value;
        var description = txtDescription.Text;

        if (amount <= 0m)
        {
            MessageBox.Show(
                this,
                "Lütfen 0'dan büyük bir tutar giriniz.",
                "Geçersiz Tutar",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            nudAmount.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            MessageBox.Show(
                this,
                "Lütfen işlem açıklaması giriniz.",
                "Eksik Açıklama",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            txtDescription.Focus();
            return;
        }

        btnSaveTransaction.Enabled = false;
        try
        {
            if (selectedKind == CashTransactionType.ExpenseOut)
            {
                if (selectedPaymentType == PaymentType.Cash)
                {
                    var netCash = await GetTodayNetCashAsync();
                    var roundedAmount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);

                    if (roundedAmount > netCash)
                    {
                        var confirm = MessageBox.Show(
                            this,
                            $"Girilen nakit masraf kasadaki mevcut nakitten ({netCash:N2} TL) fazla. Yine de kaydedilsin mi?",
                            "Kasa Nakit Uyarısı",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning,
                            MessageBoxDefaultButton.Button2);

                        if (confirm != DialogResult.Yes)
                        {
                            return;
                        }
                    }
                }

                await _cashExpenseService.AddExpenseAsync(amount, description, selectedPaymentType);
            }
            else
            {
                await _cashExpenseService.AddManualCashInAsync(amount, description);
            }

            if (IsDisposed)
            {
                return;
            }

            ClearCashActionInputs();

            if (dtpReportDate.Value.Date != DateTime.Today)
            {
                _isInitializing = true;
                try
                {
                    dtpReportDate.Value = DateTime.Today;
                }
                finally
                {
                    _isInitializing = false;
                }
            }

            await LoadReportAsync();
        }
        catch (BusinessException ex)
        {
            if (!IsDisposed)
            {
                MessageBox.Show(this, ex.Message, "İşlem Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                MessageBox.Show(
                    this,
                    $"Kasa hareketi kaydedilirken hata oluştu: {ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        finally
        {
            if (!IsDisposed)
            {
                btnSaveTransaction.Enabled = true;
            }
        }
    }

    private async Task<decimal> GetTodayNetCashAsync()
    {
        if (_currentReport is not null
            && _currentReport.ReportDate.Date == DateTime.Today
            && dtpReportDate.Value.Date == DateTime.Today)
        {
            return _currentReport.NetCashInDrawer;
        }

        var todayReport = await _cashReportService.GetDailyReportAsync(DateTime.Today);
        return todayReport.NetCashInDrawer;
    }

    private void ClearCashActionInputs()
    {
        nudAmount.Value = 0m;
        txtDescription.Clear();
    }

    private async void BtnExportCsv_Click(object? sender, EventArgs e)
    {
        if (_currentReport is null)
        {
            await LoadReportAsync();
        }

        if (_currentReport is null || IsDisposed)
        {
            return;
        }

        using var saveDialog = new SaveFileDialog
        {
            Title = "Günlük Kasa Raporunu CSV Olarak Dışa Aktar",
            Filter = "CSV Dosyaları (*.csv)|*.csv|Tüm Dosyalar (*.*)|*.*",
            DefaultExt = "csv",
            AddExtension = true,
            OverwritePrompt = true,
            FileName = $"KasaRaporu_{_currentReport.ReportDate:yyyyMMdd}.csv"
        };

        if (saveDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            var csvContent = BuildCsvContent(_currentReport, _currentTransactions);
            var utf8WithBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
            await File.WriteAllTextAsync(saveDialog.FileName, csvContent, utf8WithBom);

            if (!IsDisposed)
            {
                MessageBox.Show(
                    this,
                    $"Günlük kasa raporu başarıyla dışa aktarıldı:\n{saveDialog.FileName}",
                    "Dışa Aktarım Tamamlandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                MessageBox.Show(
                    this,
                    $"CSV dosyası oluşturulurken hata oluştu: {ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }

    private static string BuildCsvContent(DailyCashReport report, IReadOnlyList<CashTransaction> transactions)
    {
        var sb = new StringBuilder();

        sb.AppendLine(JoinCsvRow("GÜNLÜK KASA RAPORU (Z RAPORU)", string.Empty));
        sb.AppendLine(JoinCsvRow("Rapor Tarihi", report.ReportDate.ToString("dd.MM.yyyy", TrCulture)));
        sb.AppendLine(JoinCsvRow("Fiş Sayısı", report.TotalSaleCount.ToString(TrCulture)));
        sb.AppendLine(JoinCsvRow("Nakit Satış (TL)", report.CashSalesTotal.ToString("N2", TrCulture)));
        sb.AppendLine(JoinCsvRow("Kartlı Satış (TL)", report.CardSalesTotal.ToString("N2", TrCulture)));
        sb.AppendLine(JoinCsvRow("İadeler Toplamı (TL)", report.RefundsTotal.ToString("N2", TrCulture)));
        sb.AppendLine(JoinCsvRow("Kasa Çıkışları (Masraf) (TL)", report.ExpensesTotal.ToString("N2", TrCulture)));
        sb.AppendLine(JoinCsvRow("Kasadaki Net Nakit (TL)", report.NetCashInDrawer.ToString("N2", TrCulture)));
        sb.AppendLine(JoinCsvRow("Toplam Ciro (TL)", report.GrandTotalRevenue.ToString("N2", TrCulture)));
        sb.AppendLine();

        sb.AppendLine(JoinCsvRow("Saat", "İşlem Türü", "Ödeme Tipi", "Tutar", "Açıklama"));

        foreach (var tx in transactions)
        {
            sb.AppendLine(JoinCsvRow(
                tx.TransactionDate.ToString("HH:mm:ss", TrCulture),
                FormatTransactionType(tx.TransactionType),
                FormatPaymentType(tx.PaymentType),
                tx.Amount.ToString("N2", TrCulture),
                tx.Description ?? string.Empty));
        }

        return sb.ToString();
    }

    private static string JoinCsvRow(params string[] fields)
    {
        return string.Join(';', fields.Select(EscapeCsvField));
    }

    private static string EscapeCsvField(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var needsQuotes = value.Contains(';')
            || value.Contains('"')
            || value.Contains('\r')
            || value.Contains('\n');

        if (!needsQuotes)
        {
            return value;
        }

        return $"\"{value.Replace("\"", "\"\"")}\"";
    }

    private void DgvTransactions_DataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        e.ThrowException = false;
    }

    private void DgvTransactions_RowPrePaint(object? sender, DataGridViewRowPrePaintEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvTransactions.Rows.Count)
        {
            return;
        }

        var row = dgvTransactions.Rows[e.RowIndex];
        if (row.DataBoundItem is not CashTransactionRow item)
        {
            return;
        }

        row.DefaultCellStyle.ForeColor = item.RawType switch
        {
            CashTransactionType.ExpenseOut => ExpenseRowTextColor,
            CashTransactionType.RefundOut => RefundRowTextColor,
            CashTransactionType.ManualIn => ManualInRowTextColor,
            _ => dgvTransactions.DefaultCellStyle.ForeColor
        };
    }

    private static string FormatCurrency(decimal amount)
    {
        return $"{amount.ToString("N2", TrCulture)} TL";
    }

    private static string FormatTransactionType(CashTransactionType transactionType)
    {
        return transactionType switch
        {
            CashTransactionType.SaleIn => "Satış Girişi",
            CashTransactionType.RefundOut => "İade Çıkışı",
            CashTransactionType.ExpenseOut => "Masraf / Kasa Çıkışı",
            CashTransactionType.ManualIn => "Kasa Nakit Girişi",
            _ => transactionType.ToString()
        };
    }

    private static string FormatPaymentType(PaymentType paymentType)
    {
        return paymentType switch
        {
            PaymentType.Cash => "Nakit",
            PaymentType.Card => "Kart",
            _ => paymentType.ToString()
        };
    }

    private sealed record TransactionKindItem(CashTransactionType Type, string DisplayText);

    private sealed record PaymentTypeItem(PaymentType Type, string DisplayText);

    private sealed record CashTransactionRow(
        string TimeText,
        string TransactionTypeText,
        string PaymentTypeText,
        decimal Amount,
        string Description,
        CashTransactionType RawType);
}
