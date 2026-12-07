#nullable enable

namespace Kirtasiye.UI.Forms;

partial class PosForm
{
    private System.ComponentModel.IContainer? components = null;
    private Panel pnlTop = null!;
    private TableLayoutPanel tlpTop = null!;
    private FlowLayoutPanel flpBarcodeRow = null!;
    private Label lblBarcode = null!;
    private TextBox txtBarcode = null!;
    private Button btnAdd = null!;
    private Button btnClearCart = null!;
    private FlowLayoutPanel flpLastReceipt = null!;
    private Label lblLastReceipt = null!;
    private Button btnCopyReceipt = null!;
    private FlowLayoutPanel flpQuickSearch = null!;
    private Label lblQuickSearch = null!;
    private TextBox txtQuickSearch = null!;
    private ComboBox cmbQuickProducts = null!;
    private Label lblQuickCount = null!;
    private Panel pnlCartContainer = null!;
    private DataGridView dgvCart = null!;
    private DataGridViewTextBoxColumn colBarcode = null!;
    private DataGridViewTextBoxColumn colProductName = null!;
    private DataGridViewTextBoxColumn colAvailableStock = null!;
    private DataGridViewTextBoxColumn colUnitPrice = null!;
    private DataGridViewTextBoxColumn colQuantity = null!;
    private DataGridViewTextBoxColumn colLineTotal = null!;
    private DataGridViewButtonColumn colDelete = null!;
    private Panel pnlSummary = null!;
    private TableLayoutPanel tlpSummary = null!;
    private Label lblSummaryHeader = null!;
    private Label lblSubTotalTitle = null!;
    private Label lblSubTotalValue = null!;
    private Label lblDiscountTitle = null!;
    private NumericUpDown nudDiscount = null!;
    private Panel pnlNetTotalCard = null!;
    private TableLayoutPanel tlpNetTotal = null!;
    private Label lblNetTotalTitle = null!;
    private Label lblNetTotalValue = null!;
    private Label lblReceivedCashTitle = null!;
    private NumericUpDown nudReceivedCash = null!;
    private Label lblChangeTitle = null!;
    private Label lblChangeValue = null!;
    private Label lblStockWarning = null!;
    private Button btnCompleteCash = null!;
    private Button btnCompleteCard = null!;
    private Label lblStatus = null!;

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
        var stockCellStyle = new DataGridViewCellStyle();
        var unitPriceCellStyle = new DataGridViewCellStyle();
        var quantityCellStyle = new DataGridViewCellStyle();
        var lineTotalCellStyle = new DataGridViewCellStyle();
        var deleteCellStyle = new DataGridViewCellStyle();
        var headerCellStyle = new DataGridViewCellStyle();
        var defaultCellStyle = new DataGridViewCellStyle();
        pnlTop = new Panel();
        tlpTop = new TableLayoutPanel();
        flpBarcodeRow = new FlowLayoutPanel();
        lblBarcode = new Label();
        txtBarcode = new TextBox();
        btnAdd = new Button();
        btnClearCart = new Button();
        flpLastReceipt = new FlowLayoutPanel();
        lblLastReceipt = new Label();
        btnCopyReceipt = new Button();
        flpQuickSearch = new FlowLayoutPanel();
        lblQuickSearch = new Label();
        txtQuickSearch = new TextBox();
        cmbQuickProducts = new ComboBox();
        lblQuickCount = new Label();
        pnlCartContainer = new Panel();
        dgvCart = new DataGridView();
        colBarcode = new DataGridViewTextBoxColumn();
        colProductName = new DataGridViewTextBoxColumn();
        colAvailableStock = new DataGridViewTextBoxColumn();
        colUnitPrice = new DataGridViewTextBoxColumn();
        colQuantity = new DataGridViewTextBoxColumn();
        colLineTotal = new DataGridViewTextBoxColumn();
        colDelete = new DataGridViewButtonColumn();
        pnlSummary = new Panel();
        tlpSummary = new TableLayoutPanel();
        lblSummaryHeader = new Label();
        lblSubTotalTitle = new Label();
        lblSubTotalValue = new Label();
        lblDiscountTitle = new Label();
        nudDiscount = new NumericUpDown();
        pnlNetTotalCard = new Panel();
        tlpNetTotal = new TableLayoutPanel();
        lblNetTotalTitle = new Label();
        lblNetTotalValue = new Label();
        lblReceivedCashTitle = new Label();
        nudReceivedCash = new NumericUpDown();
        lblChangeTitle = new Label();
        lblChangeValue = new Label();
        lblStockWarning = new Label();
        btnCompleteCash = new Button();
        btnCompleteCard = new Button();
        lblStatus = new Label();
        pnlTop.SuspendLayout();
        tlpTop.SuspendLayout();
        flpBarcodeRow.SuspendLayout();
        flpLastReceipt.SuspendLayout();
        flpQuickSearch.SuspendLayout();
        pnlCartContainer.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
        pnlSummary.SuspendLayout();
        tlpSummary.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudDiscount).BeginInit();
        pnlNetTotalCard.SuspendLayout();
        tlpNetTotal.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudReceivedCash).BeginInit();
        SuspendLayout();
        //
        // pnlTop
        //
        pnlTop.AutoSize = true;
        pnlTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlTop.BackColor = Color.White;
        pnlTop.Controls.Add(tlpTop);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Name = "pnlTop";
        pnlTop.Padding = new Padding(12, 10, 12, 10);
        pnlTop.TabIndex = 0;
        //
        // tlpTop
        //
        tlpTop.AutoSize = true;
        tlpTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpTop.ColumnCount = 2;
        tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpTop.Controls.Add(flpBarcodeRow, 0, 0);
        tlpTop.Controls.Add(flpLastReceipt, 1, 0);
        tlpTop.Controls.Add(flpQuickSearch, 0, 1);
        tlpTop.Dock = DockStyle.Fill;
        tlpTop.Name = "tlpTop";
        tlpTop.RowCount = 2;
        tlpTop.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpTop.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpTop.TabIndex = 0;
        //
        // flpBarcodeRow
        //
        flpBarcodeRow.AutoSize = true;
        flpBarcodeRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpBarcodeRow.Controls.Add(lblBarcode);
        flpBarcodeRow.Controls.Add(txtBarcode);
        flpBarcodeRow.Controls.Add(btnAdd);
        flpBarcodeRow.Controls.Add(btnClearCart);
        flpBarcodeRow.Dock = DockStyle.Fill;
        flpBarcodeRow.Margin = new Padding(0, 0, 12, 8);
        flpBarcodeRow.Name = "flpBarcodeRow";
        flpBarcodeRow.TabIndex = 0;
        flpBarcodeRow.WrapContents = true;
        //
        // lblBarcode
        //
        lblBarcode.AutoSize = true;
        lblBarcode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblBarcode.ForeColor = Color.FromArgb(15, 23, 42);
        lblBarcode.Margin = new Padding(0, 7, 8, 3);
        lblBarcode.Name = "lblBarcode";
        lblBarcode.TabIndex = 0;
        lblBarcode.Text = "Barkod:";
        //
        // txtBarcode
        //
        txtBarcode.Font = new Font("Segoe UI", 10F);
        txtBarcode.Margin = new Padding(0, 2, 10, 2);
        txtBarcode.Name = "txtBarcode";
        txtBarcode.PlaceholderText = "Barkod okutun veya yazın...";
        txtBarcode.Size = new Size(230, 25);
        txtBarcode.TabIndex = 1;
        txtBarcode.Tag = "BarcodeInput";
        //
        // btnAdd
        //
        btnAdd.BackColor = Color.FromArgb(37, 99, 235);
        btnAdd.Cursor = Cursors.Hand;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAdd.ForeColor = Color.White;
        btnAdd.Margin = new Padding(0, 0, 8, 0);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(95, 31);
        btnAdd.TabIndex = 2;
        btnAdd.Text = "Ekle";
        btnAdd.UseVisualStyleBackColor = false;
        //
        // btnClearCart
        //
        btnClearCart.BackColor = Color.FromArgb(220, 38, 38);
        btnClearCart.Cursor = Cursors.Hand;
        btnClearCart.FlatAppearance.BorderSize = 0;
        btnClearCart.FlatStyle = FlatStyle.Flat;
        btnClearCart.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnClearCart.ForeColor = Color.White;
        btnClearCart.Margin = new Padding(0);
        btnClearCart.Name = "btnClearCart";
        btnClearCart.Size = new Size(135, 31);
        btnClearCart.TabIndex = 3;
        btnClearCart.Text = "Sepeti Temizle";
        btnClearCart.UseVisualStyleBackColor = false;
        //
        // flpLastReceipt
        //
        flpLastReceipt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        flpLastReceipt.AutoSize = true;
        flpLastReceipt.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpLastReceipt.Controls.Add(lblLastReceipt);
        flpLastReceipt.Controls.Add(btnCopyReceipt);
        flpLastReceipt.Margin = new Padding(0, 0, 0, 8);
        flpLastReceipt.Name = "flpLastReceipt";
        flpLastReceipt.TabIndex = 1;
        flpLastReceipt.WrapContents = false;
        //
        // lblLastReceipt
        //
        lblLastReceipt.AutoSize = true;
        lblLastReceipt.BackColor = Color.FromArgb(241, 245, 249);
        lblLastReceipt.BorderStyle = BorderStyle.FixedSingle;
        lblLastReceipt.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblLastReceipt.ForeColor = Color.FromArgb(15, 23, 42);
        lblLastReceipt.Margin = new Padding(0, 1, 6, 0);
        lblLastReceipt.Name = "lblLastReceipt";
        lblLastReceipt.Padding = new Padding(8, 5, 8, 5);
        lblLastReceipt.TabIndex = 0;
        lblLastReceipt.Text = "Son Fiş: -";
        //
        // btnCopyReceipt
        //
        btnCopyReceipt.BackColor = Color.FromArgb(71, 85, 105);
        btnCopyReceipt.Cursor = Cursors.Hand;
        btnCopyReceipt.Enabled = false;
        btnCopyReceipt.FlatAppearance.BorderSize = 0;
        btnCopyReceipt.FlatStyle = FlatStyle.Flat;
        btnCopyReceipt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnCopyReceipt.ForeColor = Color.White;
        btnCopyReceipt.Margin = new Padding(0);
        btnCopyReceipt.Name = "btnCopyReceipt";
        btnCopyReceipt.Size = new Size(82, 31);
        btnCopyReceipt.TabIndex = 1;
        btnCopyReceipt.Text = "Kopyala";
        btnCopyReceipt.UseVisualStyleBackColor = false;
        //
        // flpQuickSearch
        //
        flpQuickSearch.AutoSize = true;
        flpQuickSearch.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpTop.SetColumnSpan(flpQuickSearch, 2);
        flpQuickSearch.Controls.Add(lblQuickSearch);
        flpQuickSearch.Controls.Add(txtQuickSearch);
        flpQuickSearch.Controls.Add(cmbQuickProducts);
        flpQuickSearch.Controls.Add(lblQuickCount);
        flpQuickSearch.Dock = DockStyle.Fill;
        flpQuickSearch.Margin = new Padding(0);
        flpQuickSearch.Name = "flpQuickSearch";
        flpQuickSearch.TabIndex = 2;
        flpQuickSearch.WrapContents = true;
        //
        // lblQuickSearch
        //
        lblQuickSearch.AutoSize = true;
        lblQuickSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblQuickSearch.ForeColor = Color.FromArgb(51, 65, 85);
        lblQuickSearch.Margin = new Padding(0, 6, 8, 3);
        lblQuickSearch.Name = "lblQuickSearch";
        lblQuickSearch.TabIndex = 0;
        lblQuickSearch.Text = "Hızlı Ürün Ara:";
        //
        // txtQuickSearch
        //
        txtQuickSearch.Font = new Font("Segoe UI", 9.5F);
        txtQuickSearch.Margin = new Padding(0, 2, 10, 2);
        txtQuickSearch.Name = "txtQuickSearch";
        txtQuickSearch.PlaceholderText = "Ürün adı veya barkod ile filtrele...";
        txtQuickSearch.Size = new Size(220, 24);
        txtQuickSearch.TabIndex = 1;
        //
        // cmbQuickProducts
        //
        cmbQuickProducts.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbQuickProducts.Font = new Font("Segoe UI", 9.5F);
        cmbQuickProducts.FormattingEnabled = true;
        cmbQuickProducts.Margin = new Padding(0, 2, 10, 2);
        cmbQuickProducts.Name = "cmbQuickProducts";
        cmbQuickProducts.Size = new Size(380, 24);
        cmbQuickProducts.TabIndex = 2;
        //
        // lblQuickCount
        //
        lblQuickCount.AutoSize = true;
        lblQuickCount.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblQuickCount.ForeColor = Color.FromArgb(100, 116, 139);
        lblQuickCount.Margin = new Padding(0, 6, 0, 2);
        lblQuickCount.Name = "lblQuickCount";
        lblQuickCount.TabIndex = 3;
        lblQuickCount.Text = "0 aktif ürün";
        //
        // pnlCartContainer
        //
        pnlCartContainer.BackColor = Color.FromArgb(241, 245, 249);
        pnlCartContainer.Controls.Add(dgvCart);
        pnlCartContainer.Dock = DockStyle.Fill;
        pnlCartContainer.Name = "pnlCartContainer";
        pnlCartContainer.Padding = new Padding(12, 10, 12, 10);
        pnlCartContainer.TabIndex = 1;
        //
        // dgvCart
        //
        dgvCart.AllowUserToAddRows = false;
        dgvCart.AllowUserToDeleteRows = false;
        dgvCart.AutoGenerateColumns = false;
        dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCart.BackgroundColor = Color.White;
        dgvCart.BorderStyle = BorderStyle.FixedSingle;
        headerCellStyle.BackColor = Color.FromArgb(241, 245, 249);
        headerCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        headerCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
        dgvCart.ColumnHeadersDefaultCellStyle = headerCellStyle;
        dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCart.Columns.AddRange(colBarcode, colProductName, colAvailableStock, colUnitPrice, colQuantity, colLineTotal, colDelete);
        defaultCellStyle.BackColor = Color.White;
        defaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        defaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
        defaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        defaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        dgvCart.DefaultCellStyle = defaultCellStyle;
        dgvCart.Dock = DockStyle.Fill;
        dgvCart.EnableHeadersVisualStyles = false;
        dgvCart.MultiSelect = false;
        dgvCart.Name = "dgvCart";
        dgvCart.RowHeadersVisible = false;
        dgvCart.RowTemplate.Height = 32;
        dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCart.TabIndex = 0;
        //
        // colBarcode
        //
        colBarcode.DataPropertyName = "Barcode";
        colBarcode.FillWeight = 95F;
        colBarcode.HeaderText = "Barkod";
        colBarcode.MinimumWidth = 90;
        colBarcode.Name = "colBarcode";
        colBarcode.ReadOnly = true;
        //
        // colProductName
        //
        colProductName.DataPropertyName = "ProductName";
        colProductName.FillWeight = 180F;
        colProductName.HeaderText = "Ürün Adı";
        colProductName.MinimumWidth = 140;
        colProductName.Name = "colProductName";
        colProductName.ReadOnly = true;
        //
        // colAvailableStock
        //
        colAvailableStock.DataPropertyName = "AvailableStock";
        stockCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colAvailableStock.DefaultCellStyle = stockCellStyle;
        colAvailableStock.FillWeight = 70F;
        colAvailableStock.HeaderText = "Mevcut Stok";
        colAvailableStock.MinimumWidth = 70;
        colAvailableStock.Name = "colAvailableStock";
        colAvailableStock.ReadOnly = true;
        //
        // colUnitPrice
        //
        colUnitPrice.DataPropertyName = "UnitPrice";
        unitPriceCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        unitPriceCellStyle.Format = "N2";
        colUnitPrice.DefaultCellStyle = unitPriceCellStyle;
        colUnitPrice.FillWeight = 85F;
        colUnitPrice.HeaderText = "Birim Fiyat";
        colUnitPrice.MinimumWidth = 80;
        colUnitPrice.Name = "colUnitPrice";
        colUnitPrice.ReadOnly = true;
        //
        // colQuantity
        //
        colQuantity.DataPropertyName = "Quantity";
        quantityCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        quantityCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        colQuantity.DefaultCellStyle = quantityCellStyle;
        colQuantity.FillWeight = 65F;
        colQuantity.HeaderText = "Adet";
        colQuantity.MinimumWidth = 65;
        colQuantity.Name = "colQuantity";
        //
        // colLineTotal
        //
        colLineTotal.DataPropertyName = "LineTotal";
        lineTotalCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        lineTotalCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lineTotalCellStyle.Format = "N2";
        colLineTotal.DefaultCellStyle = lineTotalCellStyle;
        colLineTotal.FillWeight = 90F;
        colLineTotal.HeaderText = "Satır Toplamı";
        colLineTotal.MinimumWidth = 85;
        colLineTotal.Name = "colLineTotal";
        colLineTotal.ReadOnly = true;
        //
        // colDelete
        //
        deleteCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        deleteCellStyle.BackColor = Color.FromArgb(254, 226, 226);
        deleteCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        deleteCellStyle.ForeColor = Color.FromArgb(185, 28, 28);
        deleteCellStyle.SelectionBackColor = Color.FromArgb(220, 38, 38);
        deleteCellStyle.SelectionForeColor = Color.White;
        colDelete.DefaultCellStyle = deleteCellStyle;
        colDelete.FillWeight = 55F;
        colDelete.FlatStyle = FlatStyle.Flat;
        colDelete.HeaderText = "Sil";
        colDelete.MinimumWidth = 55;
        colDelete.Name = "colDelete";
        colDelete.Text = "Sil";
        colDelete.UseColumnTextForButtonValue = true;
        //
        // pnlSummary
        //
        pnlSummary.BackColor = Color.White;
        pnlSummary.BorderStyle = BorderStyle.FixedSingle;
        pnlSummary.Controls.Add(tlpSummary);
        pnlSummary.Dock = DockStyle.Right;
        pnlSummary.Name = "pnlSummary";
        pnlSummary.Padding = new Padding(14);
        pnlSummary.Size = new Size(340, 500);
        pnlSummary.TabIndex = 2;
        //
        // tlpSummary
        //
        tlpSummary.ColumnCount = 2;
        tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
        tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
        tlpSummary.Controls.Add(lblSummaryHeader, 0, 0);
        tlpSummary.Controls.Add(lblSubTotalTitle, 0, 1);
        tlpSummary.Controls.Add(lblSubTotalValue, 1, 1);
        tlpSummary.Controls.Add(lblDiscountTitle, 0, 2);
        tlpSummary.Controls.Add(nudDiscount, 1, 2);
        tlpSummary.Controls.Add(pnlNetTotalCard, 0, 3);
        tlpSummary.Controls.Add(lblReceivedCashTitle, 0, 4);
        tlpSummary.Controls.Add(nudReceivedCash, 1, 4);
        tlpSummary.Controls.Add(lblChangeTitle, 0, 5);
        tlpSummary.Controls.Add(lblChangeValue, 1, 5);
        tlpSummary.Controls.Add(lblStockWarning, 0, 6);
        tlpSummary.Controls.Add(btnCompleteCash, 0, 8);
        tlpSummary.Controls.Add(btnCompleteCard, 0, 9);
        tlpSummary.Dock = DockStyle.Fill;
        tlpSummary.Name = "tlpSummary";
        tlpSummary.RowCount = 10;
        tlpSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSummary.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSummary.TabIndex = 0;
        //
        // lblSummaryHeader
        //
        lblSummaryHeader.AutoSize = true;
        tlpSummary.SetColumnSpan(lblSummaryHeader, 2);
        lblSummaryHeader.Dock = DockStyle.Fill;
        lblSummaryHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblSummaryHeader.ForeColor = Color.FromArgb(15, 23, 42);
        lblSummaryHeader.Margin = new Padding(0, 0, 0, 12);
        lblSummaryHeader.Name = "lblSummaryHeader";
        lblSummaryHeader.TabIndex = 0;
        lblSummaryHeader.Text = "Satış Özeti";
        //
        // lblSubTotalTitle
        //
        lblSubTotalTitle.Anchor = AnchorStyles.Left;
        lblSubTotalTitle.AutoSize = true;
        lblSubTotalTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSubTotalTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblSubTotalTitle.Margin = new Padding(0, 6, 4, 6);
        lblSubTotalTitle.Name = "lblSubTotalTitle";
        lblSubTotalTitle.TabIndex = 1;
        lblSubTotalTitle.Text = "Ara Toplam:";
        //
        // lblSubTotalValue
        //
        lblSubTotalValue.Dock = DockStyle.Fill;
        lblSubTotalValue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblSubTotalValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblSubTotalValue.Margin = new Padding(4, 6, 0, 6);
        lblSubTotalValue.Name = "lblSubTotalValue";
        lblSubTotalValue.TabIndex = 2;
        lblSubTotalValue.Text = "0,00 TL";
        lblSubTotalValue.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblDiscountTitle
        //
        lblDiscountTitle.Anchor = AnchorStyles.Left;
        lblDiscountTitle.AutoSize = true;
        lblDiscountTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblDiscountTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblDiscountTitle.Margin = new Padding(0, 8, 4, 8);
        lblDiscountTitle.Name = "lblDiscountTitle";
        lblDiscountTitle.TabIndex = 3;
        lblDiscountTitle.Text = "İndirim (TL):";
        //
        // nudDiscount
        //
        nudDiscount.DecimalPlaces = 2;
        nudDiscount.Dock = DockStyle.Fill;
        nudDiscount.Font = new Font("Segoe UI", 10.5F);
        nudDiscount.Margin = new Padding(4, 6, 0, 6);
        nudDiscount.Maximum = new decimal(new int[] { 0, 0, 0, 0 });
        nudDiscount.Name = "nudDiscount";
        nudDiscount.TabIndex = 4;
        nudDiscount.TextAlign = HorizontalAlignment.Right;
        nudDiscount.ThousandsSeparator = true;
        //
        // pnlNetTotalCard
        //
        pnlNetTotalCard.AutoSize = true;
        pnlNetTotalCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNetTotalCard.BackColor = Color.FromArgb(15, 23, 42);
        tlpSummary.SetColumnSpan(pnlNetTotalCard, 2);
        pnlNetTotalCard.Controls.Add(tlpNetTotal);
        pnlNetTotalCard.Dock = DockStyle.Fill;
        pnlNetTotalCard.Margin = new Padding(0, 12, 0, 14);
        pnlNetTotalCard.Name = "pnlNetTotalCard";
        pnlNetTotalCard.Padding = new Padding(12, 10, 12, 10);
        pnlNetTotalCard.TabIndex = 5;
        //
        // tlpNetTotal
        //
        tlpNetTotal.AutoSize = true;
        tlpNetTotal.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpNetTotal.ColumnCount = 1;
        tlpNetTotal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpNetTotal.Controls.Add(lblNetTotalTitle, 0, 0);
        tlpNetTotal.Controls.Add(lblNetTotalValue, 0, 1);
        tlpNetTotal.Dock = DockStyle.Fill;
        tlpNetTotal.Name = "tlpNetTotal";
        tlpNetTotal.RowCount = 2;
        tlpNetTotal.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpNetTotal.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpNetTotal.TabIndex = 0;
        //
        // lblNetTotalTitle
        //
        lblNetTotalTitle.AutoSize = true;
        lblNetTotalTitle.Dock = DockStyle.Fill;
        lblNetTotalTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblNetTotalTitle.ForeColor = Color.FromArgb(148, 163, 184);
        lblNetTotalTitle.Margin = new Padding(0, 0, 0, 2);
        lblNetTotalTitle.Name = "lblNetTotalTitle";
        lblNetTotalTitle.TabIndex = 0;
        lblNetTotalTitle.Text = "NET TOPLAM";
        //
        // lblNetTotalValue
        //
        lblNetTotalValue.AutoSize = true;
        lblNetTotalValue.Dock = DockStyle.Fill;
        lblNetTotalValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblNetTotalValue.ForeColor = Color.White;
        lblNetTotalValue.Margin = new Padding(0);
        lblNetTotalValue.Name = "lblNetTotalValue";
        lblNetTotalValue.TabIndex = 1;
        lblNetTotalValue.Text = "0,00 TL";
        lblNetTotalValue.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblReceivedCashTitle
        //
        lblReceivedCashTitle.Anchor = AnchorStyles.Left;
        lblReceivedCashTitle.AutoSize = true;
        lblReceivedCashTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblReceivedCashTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblReceivedCashTitle.Margin = new Padding(0, 8, 4, 8);
        lblReceivedCashTitle.Name = "lblReceivedCashTitle";
        lblReceivedCashTitle.TabIndex = 6;
        lblReceivedCashTitle.Text = "Alınan Nakit:";
        //
        // nudReceivedCash
        //
        nudReceivedCash.DecimalPlaces = 2;
        nudReceivedCash.Dock = DockStyle.Fill;
        nudReceivedCash.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        nudReceivedCash.Margin = new Padding(4, 6, 0, 6);
        nudReceivedCash.Maximum = new decimal(new int[] { 999999999, 0, 0, 131072 });
        nudReceivedCash.Name = "nudReceivedCash";
        nudReceivedCash.TabIndex = 7;
        nudReceivedCash.TextAlign = HorizontalAlignment.Right;
        nudReceivedCash.ThousandsSeparator = true;
        //
        // lblChangeTitle
        //
        lblChangeTitle.Anchor = AnchorStyles.Left;
        lblChangeTitle.AutoSize = true;
        lblChangeTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblChangeTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblChangeTitle.Margin = new Padding(0, 8, 4, 8);
        lblChangeTitle.Name = "lblChangeTitle";
        lblChangeTitle.TabIndex = 8;
        lblChangeTitle.Text = "Para Üstü:";
        //
        // lblChangeValue
        //
        lblChangeValue.Dock = DockStyle.Fill;
        lblChangeValue.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblChangeValue.ForeColor = Color.FromArgb(21, 128, 61);
        lblChangeValue.Margin = new Padding(4, 6, 0, 6);
        lblChangeValue.Name = "lblChangeValue";
        lblChangeValue.TabIndex = 9;
        lblChangeValue.Text = "0,00 TL";
        lblChangeValue.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblStockWarning
        //
        lblStockWarning.AutoSize = true;
        lblStockWarning.BackColor = Color.FromArgb(255, 237, 213);
        tlpSummary.SetColumnSpan(lblStockWarning, 2);
        lblStockWarning.Dock = DockStyle.Fill;
        lblStockWarning.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblStockWarning.ForeColor = Color.FromArgb(154, 52, 18);
        lblStockWarning.Margin = new Padding(0, 10, 0, 6);
        lblStockWarning.Name = "lblStockWarning";
        lblStockWarning.Padding = new Padding(8, 6, 8, 6);
        lblStockWarning.TabIndex = 10;
        lblStockWarning.Text = "Uyarı: Sepette mevcut stoğu aşan ürün var!";
        lblStockWarning.Visible = false;
        //
        // btnCompleteCash
        //
        btnCompleteCash.BackColor = Color.FromArgb(22, 163, 74);
        tlpSummary.SetColumnSpan(btnCompleteCash, 2);
        btnCompleteCash.Cursor = Cursors.Hand;
        btnCompleteCash.Dock = DockStyle.Fill;
        btnCompleteCash.FlatAppearance.BorderSize = 0;
        btnCompleteCash.FlatStyle = FlatStyle.Flat;
        btnCompleteCash.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnCompleteCash.ForeColor = Color.White;
        btnCompleteCash.Height = 50;
        btnCompleteCash.Margin = new Padding(0, 8, 0, 8);
        btnCompleteCash.Name = "btnCompleteCash";
        btnCompleteCash.TabIndex = 11;
        btnCompleteCash.Text = "Nakit Satışı Tamamla (F2)";
        btnCompleteCash.UseVisualStyleBackColor = false;
        //
        // btnCompleteCard
        //
        btnCompleteCard.BackColor = Color.FromArgb(37, 99, 235);
        tlpSummary.SetColumnSpan(btnCompleteCard, 2);
        btnCompleteCard.Cursor = Cursors.Hand;
        btnCompleteCard.Dock = DockStyle.Fill;
        btnCompleteCard.FlatAppearance.BorderSize = 0;
        btnCompleteCard.FlatStyle = FlatStyle.Flat;
        btnCompleteCard.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnCompleteCard.ForeColor = Color.White;
        btnCompleteCard.Height = 50;
        btnCompleteCard.Margin = new Padding(0, 0, 0, 2);
        btnCompleteCard.Name = "btnCompleteCard";
        btnCompleteCard.TabIndex = 12;
        btnCompleteCard.Text = "Kartlı Satışı Tamamla (F3)";
        btnCompleteCard.UseVisualStyleBackColor = false;
        //
        // lblStatus
        //
        lblStatus.BackColor = Color.FromArgb(241, 245, 249);
        lblStatus.Dock = DockStyle.Bottom;
        lblStatus.Font = new Font("Segoe UI", 9F);
        lblStatus.ForeColor = Color.FromArgb(51, 65, 85);
        lblStatus.Height = 28;
        lblStatus.Name = "lblStatus";
        lblStatus.Padding = new Padding(12, 0, 12, 0);
        lblStatus.TabIndex = 3;
        lblStatus.Text = "F2: Nakit Satış  |  F3: Kartlı Satış  |  Barkod okutarak veya hızlı arama ile ürün ekleyebilirsiniz.";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        //
        // PosForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1060, 640);
        Controls.Add(pnlCartContainer);
        Controls.Add(pnlSummary);
        Controls.Add(lblStatus);
        Controls.Add(pnlTop);
        KeyPreview = true;
        Name = "PosForm";
        Text = "Hızlı Satış (POS)";
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        tlpTop.ResumeLayout(false);
        tlpTop.PerformLayout();
        flpBarcodeRow.ResumeLayout(false);
        flpBarcodeRow.PerformLayout();
        flpLastReceipt.ResumeLayout(false);
        flpLastReceipt.PerformLayout();
        flpQuickSearch.ResumeLayout(false);
        flpQuickSearch.PerformLayout();
        pnlCartContainer.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
        pnlSummary.ResumeLayout(false);
        tlpSummary.ResumeLayout(false);
        tlpSummary.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudDiscount).EndInit();
        pnlNetTotalCard.ResumeLayout(false);
        pnlNetTotalCard.PerformLayout();
        tlpNetTotal.ResumeLayout(false);
        tlpNetTotal.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudReceivedCash).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
