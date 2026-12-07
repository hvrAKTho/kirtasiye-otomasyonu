#nullable enable

namespace Kirtasiye.UI.Forms;

partial class DailyReportForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel tlpRoot = null!;
    private Panel pnlTop = null!;
    private TableLayoutPanel tlpTop = null!;
    private FlowLayoutPanel flpDateControls = null!;
    private Label lblReportDate = null!;
    private DateTimePicker dtpReportDate = null!;
    private Button btnRefresh = null!;
    private Button btnExportCsv = null!;
    private TableLayoutPanel tlpSummaryCards = null!;
    private Panel pnlCardCashSales = null!;
    private TableLayoutPanel tlpCardCashSales = null!;
    private Label lblCardCashSalesTitle = null!;
    private Label lblCardCashSalesValue = null!;
    private Panel pnlCardCardSales = null!;
    private TableLayoutPanel tlpCardCardSales = null!;
    private Label lblCardCardSalesTitle = null!;
    private Label lblCardCardSalesValue = null!;
    private Panel pnlCardRefunds = null!;
    private TableLayoutPanel tlpCardRefunds = null!;
    private Label lblCardRefundsTitle = null!;
    private Label lblCardRefundsValue = null!;
    private Panel pnlCardExpenses = null!;
    private TableLayoutPanel tlpCardExpenses = null!;
    private Label lblCardExpensesTitle = null!;
    private Label lblCardExpensesValue = null!;
    private Panel pnlCardNetCash = null!;
    private TableLayoutPanel tlpCardNetCash = null!;
    private Label lblCardNetCashTitle = null!;
    private Label lblCardNetCashValue = null!;
    private Panel pnlCardGrandTotal = null!;
    private TableLayoutPanel tlpCardGrandTotal = null!;
    private Label lblCardGrandTotalTitle = null!;
    private Label lblCardGrandTotalValue = null!;
    private Label lblReceiptCount = null!;
    private Panel pnlCashAction = null!;
    private TableLayoutPanel tlpCashAction = null!;
    private Label lblCashActionHeader = null!;
    private TableLayoutPanel tlpCashActionFields = null!;
    private Label lblTransactionType = null!;
    private ComboBox cmbTransactionType = null!;
    private Label lblPaymentType = null!;
    private ComboBox cmbPaymentType = null!;
    private Label lblAmount = null!;
    private NumericUpDown nudAmount = null!;
    private Label lblDescription = null!;
    private TextBox txtDescription = null!;
    private Button btnSaveTransaction = null!;
    private Panel pnlTransactions = null!;
    private TableLayoutPanel tlpTransactions = null!;
    private Label lblTransactionsTitle = null!;
    private DataGridView dgvTransactions = null!;
    private DataGridViewTextBoxColumn colTime = null!;
    private DataGridViewTextBoxColumn colTransactionType = null!;
    private DataGridViewTextBoxColumn colPaymentType = null!;
    private DataGridViewTextBoxColumn colAmount = null!;
    private DataGridViewTextBoxColumn colDescription = null!;
    private Label lblGridSummary = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        var timeCellStyle = new DataGridViewCellStyle();
        var paymentTypeCellStyle = new DataGridViewCellStyle();
        var amountCellStyle = new DataGridViewCellStyle();
        tlpRoot = new TableLayoutPanel();
        pnlTop = new Panel();
        tlpTop = new TableLayoutPanel();
        flpDateControls = new FlowLayoutPanel();
        lblReportDate = new Label();
        dtpReportDate = new DateTimePicker();
        btnRefresh = new Button();
        btnExportCsv = new Button();
        tlpSummaryCards = new TableLayoutPanel();
        pnlCardCashSales = new Panel();
        tlpCardCashSales = new TableLayoutPanel();
        lblCardCashSalesTitle = new Label();
        lblCardCashSalesValue = new Label();
        pnlCardCardSales = new Panel();
        tlpCardCardSales = new TableLayoutPanel();
        lblCardCardSalesTitle = new Label();
        lblCardCardSalesValue = new Label();
        pnlCardRefunds = new Panel();
        tlpCardRefunds = new TableLayoutPanel();
        lblCardRefundsTitle = new Label();
        lblCardRefundsValue = new Label();
        pnlCardExpenses = new Panel();
        tlpCardExpenses = new TableLayoutPanel();
        lblCardExpensesTitle = new Label();
        lblCardExpensesValue = new Label();
        pnlCardNetCash = new Panel();
        tlpCardNetCash = new TableLayoutPanel();
        lblCardNetCashTitle = new Label();
        lblCardNetCashValue = new Label();
        pnlCardGrandTotal = new Panel();
        tlpCardGrandTotal = new TableLayoutPanel();
        lblCardGrandTotalTitle = new Label();
        lblCardGrandTotalValue = new Label();
        lblReceiptCount = new Label();
        pnlCashAction = new Panel();
        tlpCashAction = new TableLayoutPanel();
        lblCashActionHeader = new Label();
        tlpCashActionFields = new TableLayoutPanel();
        lblTransactionType = new Label();
        cmbTransactionType = new ComboBox();
        lblPaymentType = new Label();
        cmbPaymentType = new ComboBox();
        lblAmount = new Label();
        nudAmount = new NumericUpDown();
        lblDescription = new Label();
        txtDescription = new TextBox();
        btnSaveTransaction = new Button();
        pnlTransactions = new Panel();
        tlpTransactions = new TableLayoutPanel();
        lblTransactionsTitle = new Label();
        dgvTransactions = new DataGridView();
        colTime = new DataGridViewTextBoxColumn();
        colTransactionType = new DataGridViewTextBoxColumn();
        colPaymentType = new DataGridViewTextBoxColumn();
        colAmount = new DataGridViewTextBoxColumn();
        colDescription = new DataGridViewTextBoxColumn();
        lblGridSummary = new Label();
        tlpRoot.SuspendLayout();
        pnlTop.SuspendLayout();
        tlpTop.SuspendLayout();
        flpDateControls.SuspendLayout();
        tlpSummaryCards.SuspendLayout();
        pnlCardCashSales.SuspendLayout();
        tlpCardCashSales.SuspendLayout();
        pnlCardCardSales.SuspendLayout();
        tlpCardCardSales.SuspendLayout();
        pnlCardRefunds.SuspendLayout();
        tlpCardRefunds.SuspendLayout();
        pnlCardExpenses.SuspendLayout();
        tlpCardExpenses.SuspendLayout();
        pnlCardNetCash.SuspendLayout();
        tlpCardNetCash.SuspendLayout();
        pnlCardGrandTotal.SuspendLayout();
        tlpCardGrandTotal.SuspendLayout();
        pnlCashAction.SuspendLayout();
        tlpCashAction.SuspendLayout();
        tlpCashActionFields.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudAmount).BeginInit();
        pnlTransactions.SuspendLayout();
        tlpTransactions.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTransactions).BeginInit();
        SuspendLayout();
        //
        // tlpRoot
        //
        tlpRoot.ColumnCount = 1;
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpRoot.Controls.Add(pnlTop, 0, 0);
        tlpRoot.Controls.Add(tlpSummaryCards, 0, 1);
        tlpRoot.Controls.Add(pnlCashAction, 0, 2);
        tlpRoot.Controls.Add(pnlTransactions, 0, 3);
        tlpRoot.Dock = DockStyle.Fill;
        tlpRoot.Name = "tlpRoot";
        tlpRoot.RowCount = 4;
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 198F));
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpRoot.TabIndex = 0;
        //
        // pnlTop
        //
        pnlTop.AutoSize = true;
        pnlTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlTop.BackColor = Color.White;
        pnlTop.BorderStyle = BorderStyle.FixedSingle;
        pnlTop.Controls.Add(tlpTop);
        pnlTop.Dock = DockStyle.Fill;
        pnlTop.Margin = new Padding(0, 0, 0, 10);
        pnlTop.Name = "pnlTop";
        pnlTop.Padding = new Padding(12, 8, 12, 8);
        pnlTop.TabIndex = 0;
        //
        // tlpTop
        //
        tlpTop.AutoSize = true;
        tlpTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpTop.ColumnCount = 2;
        tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpTop.Controls.Add(flpDateControls, 0, 0);
        tlpTop.Controls.Add(btnExportCsv, 1, 0);
        tlpTop.Dock = DockStyle.Fill;
        tlpTop.Name = "tlpTop";
        tlpTop.RowCount = 1;
        tlpTop.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpTop.TabIndex = 0;
        //
        // flpDateControls
        //
        flpDateControls.AutoSize = true;
        flpDateControls.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpDateControls.Controls.Add(lblReportDate);
        flpDateControls.Controls.Add(dtpReportDate);
        flpDateControls.Controls.Add(btnRefresh);
        flpDateControls.Dock = DockStyle.Fill;
        flpDateControls.Margin = new Padding(0);
        flpDateControls.Name = "flpDateControls";
        flpDateControls.TabIndex = 0;
        flpDateControls.WrapContents = true;
        //
        // lblReportDate
        //
        lblReportDate.AutoSize = true;
        lblReportDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblReportDate.ForeColor = Color.FromArgb(30, 41, 59);
        lblReportDate.Margin = new Padding(0, 7, 8, 3);
        lblReportDate.Name = "lblReportDate";
        lblReportDate.TabIndex = 0;
        lblReportDate.Text = "Rapor Tarihi:";
        //
        // dtpReportDate
        //
        dtpReportDate.Font = new Font("Segoe UI", 9.5F);
        dtpReportDate.Format = DateTimePickerFormat.Short;
        dtpReportDate.Margin = new Padding(0, 3, 12, 3);
        dtpReportDate.Name = "dtpReportDate";
        dtpReportDate.Size = new Size(135, 24);
        dtpReportDate.TabIndex = 1;
        //
        // btnRefresh
        //
        btnRefresh.BackColor = Color.FromArgb(37, 99, 235);
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Margin = new Padding(0);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(105, 32);
        btnRefresh.TabIndex = 2;
        btnRefresh.Text = "Yenile";
        btnRefresh.UseVisualStyleBackColor = false;
        //
        // btnExportCsv
        //
        btnExportCsv.Anchor = AnchorStyles.Right;
        btnExportCsv.BackColor = Color.FromArgb(13, 148, 136);
        btnExportCsv.Cursor = Cursors.Hand;
        btnExportCsv.FlatAppearance.BorderSize = 0;
        btnExportCsv.FlatStyle = FlatStyle.Flat;
        btnExportCsv.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnExportCsv.ForeColor = Color.White;
        btnExportCsv.Margin = new Padding(12, 0, 0, 0);
        btnExportCsv.Name = "btnExportCsv";
        btnExportCsv.Size = new Size(185, 32);
        btnExportCsv.TabIndex = 1;
        btnExportCsv.Text = "CSV Olarak Dışa Aktar";
        btnExportCsv.UseVisualStyleBackColor = false;
        //
        // tlpSummaryCards
        //
        tlpSummaryCards.ColumnCount = 3;
        tlpSummaryCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        tlpSummaryCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        tlpSummaryCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33334F));
        tlpSummaryCards.Controls.Add(pnlCardCashSales, 0, 0);
        tlpSummaryCards.Controls.Add(pnlCardCardSales, 1, 0);
        tlpSummaryCards.Controls.Add(pnlCardRefunds, 2, 0);
        tlpSummaryCards.Controls.Add(pnlCardExpenses, 0, 1);
        tlpSummaryCards.Controls.Add(pnlCardNetCash, 1, 1);
        tlpSummaryCards.Controls.Add(pnlCardGrandTotal, 2, 1);
        tlpSummaryCards.Dock = DockStyle.Fill;
        tlpSummaryCards.Margin = new Padding(0, 0, 0, 10);
        tlpSummaryCards.Name = "tlpSummaryCards";
        tlpSummaryCards.RowCount = 2;
        tlpSummaryCards.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tlpSummaryCards.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tlpSummaryCards.TabIndex = 1;
        //
        // pnlCardCashSales
        //
        pnlCardCashSales.BackColor = Color.White;
        pnlCardCashSales.BorderStyle = BorderStyle.FixedSingle;
        pnlCardCashSales.Controls.Add(tlpCardCashSales);
        pnlCardCashSales.Dock = DockStyle.Fill;
        pnlCardCashSales.Margin = new Padding(0, 0, 6, 6);
        pnlCardCashSales.Name = "pnlCardCashSales";
        pnlCardCashSales.Padding = new Padding(12, 8, 12, 8);
        pnlCardCashSales.TabIndex = 0;
        //
        // tlpCardCashSales
        //
        tlpCardCashSales.ColumnCount = 1;
        tlpCardCashSales.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpCardCashSales.Controls.Add(lblCardCashSalesTitle, 0, 0);
        tlpCardCashSales.Controls.Add(lblCardCashSalesValue, 0, 1);
        tlpCardCashSales.Dock = DockStyle.Fill;
        tlpCardCashSales.Name = "tlpCardCashSales";
        tlpCardCashSales.RowCount = 2;
        tlpCardCashSales.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpCardCashSales.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpCardCashSales.TabIndex = 0;
        //
        // lblCardCashSalesTitle
        //
        lblCardCashSalesTitle.AutoSize = true;
        lblCardCashSalesTitle.Dock = DockStyle.Fill;
        lblCardCashSalesTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCardCashSalesTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblCardCashSalesTitle.Name = "lblCardCashSalesTitle";
        lblCardCashSalesTitle.TabIndex = 0;
        lblCardCashSalesTitle.Text = "Nakit Satış";
        //
        // lblCardCashSalesValue
        //
        lblCardCashSalesValue.Dock = DockStyle.Fill;
        lblCardCashSalesValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblCardCashSalesValue.ForeColor = Color.FromArgb(22, 163, 74);
        lblCardCashSalesValue.Name = "lblCardCashSalesValue";
        lblCardCashSalesValue.TabIndex = 1;
        lblCardCashSalesValue.Text = "0,00 TL";
        lblCardCashSalesValue.TextAlign = ContentAlignment.MiddleLeft;
        //
        // pnlCardCardSales
        //
        pnlCardCardSales.BackColor = Color.White;
        pnlCardCardSales.BorderStyle = BorderStyle.FixedSingle;
        pnlCardCardSales.Controls.Add(tlpCardCardSales);
        pnlCardCardSales.Dock = DockStyle.Fill;
        pnlCardCardSales.Margin = new Padding(6, 0, 6, 6);
        pnlCardCardSales.Name = "pnlCardCardSales";
        pnlCardCardSales.Padding = new Padding(12, 8, 12, 8);
        pnlCardCardSales.TabIndex = 1;
        //
        // tlpCardCardSales
        //
        tlpCardCardSales.ColumnCount = 1;
        tlpCardCardSales.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpCardCardSales.Controls.Add(lblCardCardSalesTitle, 0, 0);
        tlpCardCardSales.Controls.Add(lblCardCardSalesValue, 0, 1);
        tlpCardCardSales.Dock = DockStyle.Fill;
        tlpCardCardSales.Name = "tlpCardCardSales";
        tlpCardCardSales.RowCount = 2;
        tlpCardCardSales.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpCardCardSales.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpCardCardSales.TabIndex = 0;
        //
        // lblCardCardSalesTitle
        //
        lblCardCardSalesTitle.AutoSize = true;
        lblCardCardSalesTitle.Dock = DockStyle.Fill;
        lblCardCardSalesTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCardCardSalesTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblCardCardSalesTitle.Name = "lblCardCardSalesTitle";
        lblCardCardSalesTitle.TabIndex = 0;
        lblCardCardSalesTitle.Text = "Kartlı Satış";
        //
        // lblCardCardSalesValue
        //
        lblCardCardSalesValue.Dock = DockStyle.Fill;
        lblCardCardSalesValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblCardCardSalesValue.ForeColor = Color.FromArgb(37, 99, 235);
        lblCardCardSalesValue.Name = "lblCardCardSalesValue";
        lblCardCardSalesValue.TabIndex = 1;
        lblCardCardSalesValue.Text = "0,00 TL";
        lblCardCardSalesValue.TextAlign = ContentAlignment.MiddleLeft;
        //
        // pnlCardRefunds
        //
        pnlCardRefunds.BackColor = Color.White;
        pnlCardRefunds.BorderStyle = BorderStyle.FixedSingle;
        pnlCardRefunds.Controls.Add(tlpCardRefunds);
        pnlCardRefunds.Dock = DockStyle.Fill;
        pnlCardRefunds.Margin = new Padding(6, 0, 0, 6);
        pnlCardRefunds.Name = "pnlCardRefunds";
        pnlCardRefunds.Padding = new Padding(12, 8, 12, 8);
        pnlCardRefunds.TabIndex = 2;
        //
        // tlpCardRefunds
        //
        tlpCardRefunds.ColumnCount = 1;
        tlpCardRefunds.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpCardRefunds.Controls.Add(lblCardRefundsTitle, 0, 0);
        tlpCardRefunds.Controls.Add(lblCardRefundsValue, 0, 1);
        tlpCardRefunds.Dock = DockStyle.Fill;
        tlpCardRefunds.Name = "tlpCardRefunds";
        tlpCardRefunds.RowCount = 2;
        tlpCardRefunds.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpCardRefunds.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpCardRefunds.TabIndex = 0;
        //
        // lblCardRefundsTitle
        //
        lblCardRefundsTitle.AutoSize = true;
        lblCardRefundsTitle.Dock = DockStyle.Fill;
        lblCardRefundsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCardRefundsTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblCardRefundsTitle.Name = "lblCardRefundsTitle";
        lblCardRefundsTitle.TabIndex = 0;
        lblCardRefundsTitle.Text = "İadeler Toplamı";
        //
        // lblCardRefundsValue
        //
        lblCardRefundsValue.Dock = DockStyle.Fill;
        lblCardRefundsValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblCardRefundsValue.ForeColor = Color.FromArgb(217, 119, 6);
        lblCardRefundsValue.Name = "lblCardRefundsValue";
        lblCardRefundsValue.TabIndex = 1;
        lblCardRefundsValue.Text = "0,00 TL";
        lblCardRefundsValue.TextAlign = ContentAlignment.MiddleLeft;
        //
        // pnlCardExpenses
        //
        pnlCardExpenses.BackColor = Color.White;
        pnlCardExpenses.BorderStyle = BorderStyle.FixedSingle;
        pnlCardExpenses.Controls.Add(tlpCardExpenses);
        pnlCardExpenses.Dock = DockStyle.Fill;
        pnlCardExpenses.Margin = new Padding(0, 6, 6, 0);
        pnlCardExpenses.Name = "pnlCardExpenses";
        pnlCardExpenses.Padding = new Padding(12, 8, 12, 8);
        pnlCardExpenses.TabIndex = 3;
        //
        // tlpCardExpenses
        //
        tlpCardExpenses.ColumnCount = 1;
        tlpCardExpenses.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpCardExpenses.Controls.Add(lblCardExpensesTitle, 0, 0);
        tlpCardExpenses.Controls.Add(lblCardExpensesValue, 0, 1);
        tlpCardExpenses.Dock = DockStyle.Fill;
        tlpCardExpenses.Name = "tlpCardExpenses";
        tlpCardExpenses.RowCount = 2;
        tlpCardExpenses.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpCardExpenses.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpCardExpenses.TabIndex = 0;
        //
        // lblCardExpensesTitle
        //
        lblCardExpensesTitle.AutoSize = true;
        lblCardExpensesTitle.Dock = DockStyle.Fill;
        lblCardExpensesTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCardExpensesTitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblCardExpensesTitle.Name = "lblCardExpensesTitle";
        lblCardExpensesTitle.TabIndex = 0;
        lblCardExpensesTitle.Text = "Kasa Çıkışları (Masraf)";
        //
        // lblCardExpensesValue
        //
        lblCardExpensesValue.Dock = DockStyle.Fill;
        lblCardExpensesValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblCardExpensesValue.ForeColor = Color.FromArgb(220, 38, 38);
        lblCardExpensesValue.Name = "lblCardExpensesValue";
        lblCardExpensesValue.TabIndex = 1;
        lblCardExpensesValue.Text = "0,00 TL";
        lblCardExpensesValue.TextAlign = ContentAlignment.MiddleLeft;
        //
        // pnlCardNetCash
        //
        pnlCardNetCash.BackColor = Color.FromArgb(6, 95, 70);
        pnlCardNetCash.BorderStyle = BorderStyle.FixedSingle;
        pnlCardNetCash.Controls.Add(tlpCardNetCash);
        pnlCardNetCash.Dock = DockStyle.Fill;
        pnlCardNetCash.Margin = new Padding(6, 6, 6, 0);
        pnlCardNetCash.Name = "pnlCardNetCash";
        pnlCardNetCash.Padding = new Padding(12, 8, 12, 8);
        pnlCardNetCash.TabIndex = 4;
        //
        // tlpCardNetCash
        //
        tlpCardNetCash.ColumnCount = 1;
        tlpCardNetCash.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpCardNetCash.Controls.Add(lblCardNetCashTitle, 0, 0);
        tlpCardNetCash.Controls.Add(lblCardNetCashValue, 0, 1);
        tlpCardNetCash.Dock = DockStyle.Fill;
        tlpCardNetCash.Name = "tlpCardNetCash";
        tlpCardNetCash.RowCount = 2;
        tlpCardNetCash.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpCardNetCash.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpCardNetCash.TabIndex = 0;
        //
        // lblCardNetCashTitle
        //
        lblCardNetCashTitle.AutoSize = true;
        lblCardNetCashTitle.Dock = DockStyle.Fill;
        lblCardNetCashTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCardNetCashTitle.ForeColor = Color.FromArgb(209, 250, 229);
        lblCardNetCashTitle.Name = "lblCardNetCashTitle";
        lblCardNetCashTitle.TabIndex = 0;
        lblCardNetCashTitle.Text = "KASADAKİ NET NAKİT";
        //
        // lblCardNetCashValue
        //
        lblCardNetCashValue.Dock = DockStyle.Fill;
        lblCardNetCashValue.Font = new Font("Segoe UI", 17.5F, FontStyle.Bold);
        lblCardNetCashValue.ForeColor = Color.White;
        lblCardNetCashValue.Name = "lblCardNetCashValue";
        lblCardNetCashValue.TabIndex = 1;
        lblCardNetCashValue.Text = "0,00 TL";
        lblCardNetCashValue.TextAlign = ContentAlignment.MiddleLeft;
        //
        // pnlCardGrandTotal
        //
        pnlCardGrandTotal.BackColor = Color.FromArgb(241, 245, 249);
        pnlCardGrandTotal.BorderStyle = BorderStyle.FixedSingle;
        pnlCardGrandTotal.Controls.Add(tlpCardGrandTotal);
        pnlCardGrandTotal.Dock = DockStyle.Fill;
        pnlCardGrandTotal.Margin = new Padding(6, 6, 0, 0);
        pnlCardGrandTotal.Name = "pnlCardGrandTotal";
        pnlCardGrandTotal.Padding = new Padding(12, 6, 12, 6);
        pnlCardGrandTotal.TabIndex = 5;
        //
        // tlpCardGrandTotal
        //
        tlpCardGrandTotal.ColumnCount = 1;
        tlpCardGrandTotal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpCardGrandTotal.Controls.Add(lblCardGrandTotalTitle, 0, 0);
        tlpCardGrandTotal.Controls.Add(lblCardGrandTotalValue, 0, 1);
        tlpCardGrandTotal.Controls.Add(lblReceiptCount, 0, 2);
        tlpCardGrandTotal.Dock = DockStyle.Fill;
        tlpCardGrandTotal.Name = "tlpCardGrandTotal";
        tlpCardGrandTotal.RowCount = 3;
        tlpCardGrandTotal.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpCardGrandTotal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpCardGrandTotal.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpCardGrandTotal.TabIndex = 0;
        //
        // lblCardGrandTotalTitle
        //
        lblCardGrandTotalTitle.AutoSize = true;
        lblCardGrandTotalTitle.Dock = DockStyle.Fill;
        lblCardGrandTotalTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCardGrandTotalTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblCardGrandTotalTitle.Name = "lblCardGrandTotalTitle";
        lblCardGrandTotalTitle.TabIndex = 0;
        lblCardGrandTotalTitle.Text = "Toplam Ciro";
        //
        // lblCardGrandTotalValue
        //
        lblCardGrandTotalValue.Dock = DockStyle.Fill;
        lblCardGrandTotalValue.Font = new Font("Segoe UI", 15.5F, FontStyle.Bold);
        lblCardGrandTotalValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblCardGrandTotalValue.Name = "lblCardGrandTotalValue";
        lblCardGrandTotalValue.TabIndex = 1;
        lblCardGrandTotalValue.Text = "0,00 TL";
        lblCardGrandTotalValue.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblReceiptCount
        //
        lblReceiptCount.AutoSize = true;
        lblReceiptCount.Dock = DockStyle.Fill;
        lblReceiptCount.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
        lblReceiptCount.ForeColor = Color.FromArgb(71, 85, 105);
        lblReceiptCount.Name = "lblReceiptCount";
        lblReceiptCount.TabIndex = 2;
        lblReceiptCount.Text = "Fiş Sayısı: 0";
        //
        // pnlCashAction
        //
        pnlCashAction.AutoSize = true;
        pnlCashAction.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlCashAction.BackColor = Color.White;
        pnlCashAction.BorderStyle = BorderStyle.FixedSingle;
        pnlCashAction.Controls.Add(tlpCashAction);
        pnlCashAction.Dock = DockStyle.Fill;
        pnlCashAction.Margin = new Padding(0, 0, 0, 10);
        pnlCashAction.Name = "pnlCashAction";
        pnlCashAction.Padding = new Padding(12, 10, 12, 10);
        pnlCashAction.TabIndex = 2;
        //
        // tlpCashAction
        //
        tlpCashAction.AutoSize = true;
        tlpCashAction.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpCashAction.ColumnCount = 1;
        tlpCashAction.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpCashAction.Controls.Add(lblCashActionHeader, 0, 0);
        tlpCashAction.Controls.Add(tlpCashActionFields, 0, 1);
        tlpCashAction.Dock = DockStyle.Fill;
        tlpCashAction.Name = "tlpCashAction";
        tlpCashAction.RowCount = 2;
        tlpCashAction.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpCashAction.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpCashAction.TabIndex = 0;
        //
        // lblCashActionHeader
        //
        lblCashActionHeader.AutoSize = true;
        lblCashActionHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblCashActionHeader.ForeColor = Color.FromArgb(30, 41, 59);
        lblCashActionHeader.Margin = new Padding(0, 0, 0, 8);
        lblCashActionHeader.Name = "lblCashActionHeader";
        lblCashActionHeader.TabIndex = 0;
        lblCashActionHeader.Text = "Hızlı Kasa Hareketi Ekle";
        //
        // tlpCashActionFields
        //
        tlpCashActionFields.AutoSize = true;
        tlpCashActionFields.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpCashActionFields.ColumnCount = 5;
        tlpCashActionFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 215F));
        tlpCashActionFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
        tlpCashActionFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
        tlpCashActionFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpCashActionFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        tlpCashActionFields.Controls.Add(lblTransactionType, 0, 0);
        tlpCashActionFields.Controls.Add(lblPaymentType, 1, 0);
        tlpCashActionFields.Controls.Add(lblAmount, 2, 0);
        tlpCashActionFields.Controls.Add(lblDescription, 3, 0);
        tlpCashActionFields.Controls.Add(cmbTransactionType, 0, 1);
        tlpCashActionFields.Controls.Add(cmbPaymentType, 1, 1);
        tlpCashActionFields.Controls.Add(nudAmount, 2, 1);
        tlpCashActionFields.Controls.Add(txtDescription, 3, 1);
        tlpCashActionFields.Controls.Add(btnSaveTransaction, 4, 1);
        tlpCashActionFields.Dock = DockStyle.Fill;
        tlpCashActionFields.Margin = new Padding(0);
        tlpCashActionFields.Name = "tlpCashActionFields";
        tlpCashActionFields.RowCount = 2;
        tlpCashActionFields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpCashActionFields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpCashActionFields.TabIndex = 1;
        //
        // lblTransactionType
        //
        lblTransactionType.AutoSize = true;
        lblTransactionType.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
        lblTransactionType.ForeColor = Color.FromArgb(71, 85, 105);
        lblTransactionType.Margin = new Padding(0, 0, 10, 4);
        lblTransactionType.Name = "lblTransactionType";
        lblTransactionType.TabIndex = 0;
        lblTransactionType.Text = "İşlem Tipi";
        //
        // lblPaymentType
        //
        lblPaymentType.AutoSize = true;
        lblPaymentType.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
        lblPaymentType.ForeColor = Color.FromArgb(71, 85, 105);
        lblPaymentType.Margin = new Padding(0, 0, 10, 4);
        lblPaymentType.Name = "lblPaymentType";
        lblPaymentType.TabIndex = 1;
        lblPaymentType.Text = "Ödeme Tipi";
        //
        // lblAmount
        //
        lblAmount.AutoSize = true;
        lblAmount.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
        lblAmount.ForeColor = Color.FromArgb(71, 85, 105);
        lblAmount.Margin = new Padding(0, 0, 10, 4);
        lblAmount.Name = "lblAmount";
        lblAmount.TabIndex = 2;
        lblAmount.Text = "Tutar (TL)";
        //
        // lblDescription
        //
        lblDescription.AutoSize = true;
        lblDescription.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
        lblDescription.ForeColor = Color.FromArgb(71, 85, 105);
        lblDescription.Margin = new Padding(0, 0, 10, 4);
        lblDescription.Name = "lblDescription";
        lblDescription.TabIndex = 3;
        lblDescription.Text = "Açıklama";
        //
        // cmbTransactionType
        //
        cmbTransactionType.Dock = DockStyle.Fill;
        cmbTransactionType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTransactionType.Font = new Font("Segoe UI", 9.5F);
        cmbTransactionType.FormattingEnabled = true;
        cmbTransactionType.Margin = new Padding(0, 2, 10, 0);
        cmbTransactionType.Name = "cmbTransactionType";
        cmbTransactionType.TabIndex = 4;
        //
        // cmbPaymentType
        //
        cmbPaymentType.Dock = DockStyle.Fill;
        cmbPaymentType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPaymentType.Font = new Font("Segoe UI", 9.5F);
        cmbPaymentType.FormattingEnabled = true;
        cmbPaymentType.Margin = new Padding(0, 2, 10, 0);
        cmbPaymentType.Name = "cmbPaymentType";
        cmbPaymentType.TabIndex = 5;
        //
        // nudAmount
        //
        nudAmount.DecimalPlaces = 2;
        nudAmount.Dock = DockStyle.Fill;
        nudAmount.Font = new Font("Segoe UI", 9.5F);
        nudAmount.Increment = new decimal(new int[] { 10, 0, 0, 0 });
        nudAmount.Margin = new Padding(0, 2, 10, 0);
        nudAmount.Maximum = new decimal(new int[] { 999999999, 0, 0, 131072 });
        nudAmount.Name = "nudAmount";
        nudAmount.TabIndex = 6;
        nudAmount.TextAlign = HorizontalAlignment.Right;
        nudAmount.ThousandsSeparator = true;
        //
        // txtDescription
        //
        txtDescription.Dock = DockStyle.Fill;
        txtDescription.Font = new Font("Segoe UI", 9.5F);
        txtDescription.Margin = new Padding(0, 2, 10, 0);
        txtDescription.Name = "txtDescription";
        txtDescription.PlaceholderText = "Örn: Kurye, yemek, kasa açılışı...";
        txtDescription.TabIndex = 7;
        //
        // btnSaveTransaction
        //
        btnSaveTransaction.BackColor = Color.FromArgb(22, 163, 74);
        btnSaveTransaction.Cursor = Cursors.Hand;
        btnSaveTransaction.Dock = DockStyle.Fill;
        btnSaveTransaction.FlatAppearance.BorderSize = 0;
        btnSaveTransaction.FlatStyle = FlatStyle.Flat;
        btnSaveTransaction.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSaveTransaction.ForeColor = Color.White;
        btnSaveTransaction.Margin = new Padding(0);
        btnSaveTransaction.MinimumSize = new Size(0, 28);
        btnSaveTransaction.Name = "btnSaveTransaction";
        btnSaveTransaction.TabIndex = 8;
        btnSaveTransaction.Text = "Kaydet";
        btnSaveTransaction.UseVisualStyleBackColor = false;
        //
        // pnlTransactions
        //
        pnlTransactions.BackColor = Color.White;
        pnlTransactions.BorderStyle = BorderStyle.FixedSingle;
        pnlTransactions.Controls.Add(tlpTransactions);
        pnlTransactions.Dock = DockStyle.Fill;
        pnlTransactions.Margin = new Padding(0);
        pnlTransactions.Name = "pnlTransactions";
        pnlTransactions.Padding = new Padding(12, 10, 12, 10);
        pnlTransactions.TabIndex = 3;
        //
        // tlpTransactions
        //
        tlpTransactions.ColumnCount = 1;
        tlpTransactions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpTransactions.Controls.Add(lblTransactionsTitle, 0, 0);
        tlpTransactions.Controls.Add(dgvTransactions, 0, 1);
        tlpTransactions.Controls.Add(lblGridSummary, 0, 2);
        tlpTransactions.Dock = DockStyle.Fill;
        tlpTransactions.Name = "tlpTransactions";
        tlpTransactions.RowCount = 3;
        tlpTransactions.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpTransactions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpTransactions.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpTransactions.TabIndex = 0;
        //
        // lblTransactionsTitle
        //
        lblTransactionsTitle.AutoSize = true;
        lblTransactionsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTransactionsTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblTransactionsTitle.Margin = new Padding(0, 0, 0, 8);
        lblTransactionsTitle.Name = "lblTransactionsTitle";
        lblTransactionsTitle.TabIndex = 0;
        lblTransactionsTitle.Text = "Günlük Kasa Hareketleri";
        //
        // dgvTransactions
        //
        dgvTransactions.AllowUserToAddRows = false;
        dgvTransactions.AllowUserToDeleteRows = false;
        dgvTransactions.AutoGenerateColumns = false;
        dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvTransactions.BackgroundColor = Color.White;
        dgvTransactions.BorderStyle = BorderStyle.FixedSingle;
        dgvTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvTransactions.Columns.AddRange(colTime, colTransactionType, colPaymentType, colAmount, colDescription);
        dgvTransactions.Dock = DockStyle.Fill;
        dgvTransactions.Margin = new Padding(0);
        dgvTransactions.MultiSelect = false;
        dgvTransactions.Name = "dgvTransactions";
        dgvTransactions.ReadOnly = true;
        dgvTransactions.RowHeadersVisible = false;
        dgvTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvTransactions.TabIndex = 1;
        //
        // colTime
        //
        colTime.DataPropertyName = "TimeText";
        timeCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colTime.DefaultCellStyle = timeCellStyle;
        colTime.FillWeight = 65F;
        colTime.HeaderText = "Saat";
        colTime.Name = "colTime";
        colTime.ReadOnly = true;
        //
        // colTransactionType
        //
        colTransactionType.DataPropertyName = "TransactionTypeText";
        colTransactionType.FillWeight = 120F;
        colTransactionType.HeaderText = "İşlem Türü";
        colTransactionType.Name = "colTransactionType";
        colTransactionType.ReadOnly = true;
        //
        // colPaymentType
        //
        colPaymentType.DataPropertyName = "PaymentTypeText";
        paymentTypeCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colPaymentType.DefaultCellStyle = paymentTypeCellStyle;
        colPaymentType.FillWeight = 75F;
        colPaymentType.HeaderText = "Ödeme Tipi";
        colPaymentType.Name = "colPaymentType";
        colPaymentType.ReadOnly = true;
        //
        // colAmount
        //
        colAmount.DataPropertyName = "Amount";
        amountCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        amountCellStyle.Format = "N2";
        colAmount.DefaultCellStyle = amountCellStyle;
        colAmount.FillWeight = 85F;
        colAmount.HeaderText = "Tutar";
        colAmount.Name = "colAmount";
        colAmount.ReadOnly = true;
        //
        // colDescription
        //
        colDescription.DataPropertyName = "Description";
        colDescription.FillWeight = 220F;
        colDescription.HeaderText = "Açıklama";
        colDescription.Name = "colDescription";
        colDescription.ReadOnly = true;
        //
        // lblGridSummary
        //
        lblGridSummary.AutoSize = true;
        lblGridSummary.Font = new Font("Segoe UI", 8.75F);
        lblGridSummary.ForeColor = Color.FromArgb(100, 116, 139);
        lblGridSummary.Margin = new Padding(0, 6, 0, 0);
        lblGridSummary.Name = "lblGridSummary";
        lblGridSummary.TabIndex = 2;
        lblGridSummary.Text = "Toplam 0 kasa hareketi listeleniyor.";
        //
        // DailyReportForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(980, 660);
        Controls.Add(tlpRoot);
        Name = "DailyReportForm";
        Text = "Günlük Kasa Raporu (Z Raporu)";
        tlpRoot.ResumeLayout(false);
        tlpRoot.PerformLayout();
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        tlpTop.ResumeLayout(false);
        tlpTop.PerformLayout();
        flpDateControls.ResumeLayout(false);
        flpDateControls.PerformLayout();
        tlpSummaryCards.ResumeLayout(false);
        pnlCardCashSales.ResumeLayout(false);
        tlpCardCashSales.ResumeLayout(false);
        tlpCardCashSales.PerformLayout();
        pnlCardCardSales.ResumeLayout(false);
        tlpCardCardSales.ResumeLayout(false);
        tlpCardCardSales.PerformLayout();
        pnlCardRefunds.ResumeLayout(false);
        tlpCardRefunds.ResumeLayout(false);
        tlpCardRefunds.PerformLayout();
        pnlCardExpenses.ResumeLayout(false);
        tlpCardExpenses.ResumeLayout(false);
        tlpCardExpenses.PerformLayout();
        pnlCardNetCash.ResumeLayout(false);
        tlpCardNetCash.ResumeLayout(false);
        tlpCardNetCash.PerformLayout();
        pnlCardGrandTotal.ResumeLayout(false);
        tlpCardGrandTotal.ResumeLayout(false);
        tlpCardGrandTotal.PerformLayout();
        pnlCashAction.ResumeLayout(false);
        pnlCashAction.PerformLayout();
        tlpCashAction.ResumeLayout(false);
        tlpCashAction.PerformLayout();
        tlpCashActionFields.ResumeLayout(false);
        tlpCashActionFields.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudAmount).EndInit();
        pnlTransactions.ResumeLayout(false);
        tlpTransactions.ResumeLayout(false);
        tlpTransactions.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTransactions).EndInit();
        ResumeLayout(false);
    }
}
