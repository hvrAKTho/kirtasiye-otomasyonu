#nullable enable

namespace Kirtasiye.UI.Forms;

partial class StockEntryForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel tlpMain = null!;
    private Panel pnlTop = null!;
    private TableLayoutPanel tlpTop = null!;
    private TableLayoutPanel tlpProductSelector = null!;
    private Label lblBarcode = null!;
    private TableLayoutPanel tlpBarcodeRow = null!;
    private TextBox txtBarcode = null!;
    private Button btnFindBarcode = null!;
    private Label lblFilter = null!;
    private TextBox txtFilter = null!;
    private Label lblProduct = null!;
    private ComboBox cmbProduct = null!;
    private Panel pnlStockCard = null!;
    private TableLayoutPanel tlpStockCard = null!;
    private Label lblSelectedProductName = null!;
    private Label lblCurrentStockTitle = null!;
    private Label lblMinStockTitle = null!;
    private Label lblCurrentStockValue = null!;
    private Label lblMinStockValue = null!;
    private Label lblStockStatusBadge = null!;
    private TabControl tabOperations = null!;
    private TabPage tpStockIn = null!;
    private TableLayoutPanel tlpStockIn = null!;
    private Label lblAddQuantity = null!;
    private NumericUpDown nudAddQuantity = null!;
    private Label lblAddNote = null!;
    private TextBox txtAddNote = null!;
    private Button btnSaveStockIn = null!;
    private TabPage tpStockAdjust = null!;
    private TableLayoutPanel tlpStockAdjust = null!;
    private Label lblAdjustDirection = null!;
    private FlowLayoutPanel flpAdjustDirection = null!;
    private RadioButton rbDecrease = null!;
    private RadioButton rbIncrease = null!;
    private Label lblAdjustQuantity = null!;
    private NumericUpDown nudAdjustQuantity = null!;
    private Label lblAdjustReason = null!;
    private TextBox txtAdjustReason = null!;
    private Button btnSaveAdjustment = null!;
    private Panel pnlMovements = null!;
    private Label lblMovementsTitle = null!;
    private DataGridView dgvMovements = null!;
    private DataGridViewTextBoxColumn colCreatedAt = null!;
    private DataGridViewTextBoxColumn colMovementType = null!;
    private DataGridViewTextBoxColumn colQuantityChange = null!;
    private DataGridViewTextBoxColumn colReferenceId = null!;
    private DataGridViewTextBoxColumn colNote = null!;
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
        var dateCellStyle = new DataGridViewCellStyle();
        var quantityChangeCellStyle = new DataGridViewCellStyle();
        var referenceCellStyle = new DataGridViewCellStyle();
        tlpMain = new TableLayoutPanel();
        pnlTop = new Panel();
        tlpTop = new TableLayoutPanel();
        tlpProductSelector = new TableLayoutPanel();
        lblBarcode = new Label();
        tlpBarcodeRow = new TableLayoutPanel();
        txtBarcode = new TextBox();
        btnFindBarcode = new Button();
        lblFilter = new Label();
        txtFilter = new TextBox();
        lblProduct = new Label();
        cmbProduct = new ComboBox();
        pnlStockCard = new Panel();
        tlpStockCard = new TableLayoutPanel();
        lblSelectedProductName = new Label();
        lblCurrentStockTitle = new Label();
        lblMinStockTitle = new Label();
        lblCurrentStockValue = new Label();
        lblMinStockValue = new Label();
        lblStockStatusBadge = new Label();
        tabOperations = new TabControl();
        tpStockIn = new TabPage();
        tlpStockIn = new TableLayoutPanel();
        lblAddQuantity = new Label();
        nudAddQuantity = new NumericUpDown();
        lblAddNote = new Label();
        txtAddNote = new TextBox();
        btnSaveStockIn = new Button();
        tpStockAdjust = new TabPage();
        tlpStockAdjust = new TableLayoutPanel();
        lblAdjustDirection = new Label();
        flpAdjustDirection = new FlowLayoutPanel();
        rbDecrease = new RadioButton();
        rbIncrease = new RadioButton();
        lblAdjustQuantity = new Label();
        nudAdjustQuantity = new NumericUpDown();
        lblAdjustReason = new Label();
        txtAdjustReason = new TextBox();
        btnSaveAdjustment = new Button();
        pnlMovements = new Panel();
        dgvMovements = new DataGridView();
        colCreatedAt = new DataGridViewTextBoxColumn();
        colMovementType = new DataGridViewTextBoxColumn();
        colQuantityChange = new DataGridViewTextBoxColumn();
        colReferenceId = new DataGridViewTextBoxColumn();
        colNote = new DataGridViewTextBoxColumn();
        lblMovementsTitle = new Label();
        lblStatus = new Label();
        tlpMain.SuspendLayout();
        pnlTop.SuspendLayout();
        tlpTop.SuspendLayout();
        tlpProductSelector.SuspendLayout();
        tlpBarcodeRow.SuspendLayout();
        pnlStockCard.SuspendLayout();
        tlpStockCard.SuspendLayout();
        tabOperations.SuspendLayout();
        tpStockIn.SuspendLayout();
        tlpStockIn.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudAddQuantity).BeginInit();
        tpStockAdjust.SuspendLayout();
        tlpStockAdjust.SuspendLayout();
        flpAdjustDirection.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudAdjustQuantity).BeginInit();
        pnlMovements.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMovements).BeginInit();
        SuspendLayout();
        //
        // tlpMain
        //
        tlpMain.ColumnCount = 1;
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpMain.Controls.Add(pnlTop, 0, 0);
        tlpMain.Controls.Add(tabOperations, 0, 1);
        tlpMain.Controls.Add(pnlMovements, 0, 2);
        tlpMain.Dock = DockStyle.Fill;
        tlpMain.Name = "tlpMain";
        tlpMain.Padding = new Padding(12);
        tlpMain.RowCount = 3;
        tlpMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 185F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpMain.TabIndex = 0;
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
        pnlTop.Padding = new Padding(12);
        pnlTop.TabIndex = 0;
        //
        // tlpTop
        //
        tlpTop.AutoSize = true;
        tlpTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpTop.ColumnCount = 2;
        tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
        tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        tlpTop.Controls.Add(tlpProductSelector, 0, 0);
        tlpTop.Controls.Add(pnlStockCard, 1, 0);
        tlpTop.Dock = DockStyle.Fill;
        tlpTop.Margin = new Padding(0);
        tlpTop.Name = "tlpTop";
        tlpTop.RowCount = 1;
        tlpTop.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpTop.TabIndex = 0;
        //
        // tlpProductSelector
        //
        tlpProductSelector.AutoSize = true;
        tlpProductSelector.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpProductSelector.ColumnCount = 2;
        tlpProductSelector.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        tlpProductSelector.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpProductSelector.Controls.Add(lblBarcode, 0, 0);
        tlpProductSelector.Controls.Add(tlpBarcodeRow, 1, 0);
        tlpProductSelector.Controls.Add(lblFilter, 0, 1);
        tlpProductSelector.Controls.Add(txtFilter, 1, 1);
        tlpProductSelector.Controls.Add(lblProduct, 0, 2);
        tlpProductSelector.Controls.Add(cmbProduct, 1, 2);
        tlpProductSelector.Dock = DockStyle.Fill;
        tlpProductSelector.Margin = new Padding(0);
        tlpProductSelector.Name = "tlpProductSelector";
        tlpProductSelector.RowCount = 3;
        tlpProductSelector.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpProductSelector.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpProductSelector.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpProductSelector.TabIndex = 0;
        //
        // lblBarcode
        //
        lblBarcode.Anchor = AnchorStyles.Left;
        lblBarcode.AutoSize = true;
        lblBarcode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblBarcode.Margin = new Padding(0, 6, 8, 6);
        lblBarcode.Name = "lblBarcode";
        lblBarcode.TabIndex = 0;
        lblBarcode.Text = "Barkod Okut / Gir:";
        //
        // tlpBarcodeRow
        //
        tlpBarcodeRow.AutoSize = true;
        tlpBarcodeRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpBarcodeRow.ColumnCount = 2;
        tlpBarcodeRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpBarcodeRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80F));
        tlpBarcodeRow.Controls.Add(txtBarcode, 0, 0);
        tlpBarcodeRow.Controls.Add(btnFindBarcode, 1, 0);
        tlpBarcodeRow.Dock = DockStyle.Fill;
        tlpBarcodeRow.Margin = new Padding(0);
        tlpBarcodeRow.Name = "tlpBarcodeRow";
        tlpBarcodeRow.RowCount = 1;
        tlpBarcodeRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpBarcodeRow.TabIndex = 1;
        //
        // txtBarcode
        //
        txtBarcode.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtBarcode.Font = new Font("Segoe UI", 9.5F);
        txtBarcode.Margin = new Padding(0, 4, 6, 4);
        txtBarcode.Name = "txtBarcode";
        txtBarcode.PlaceholderText = "Barkodu okutup Enter tuşuna basınız...";
        txtBarcode.TabIndex = 0;
        //
        // btnFindBarcode
        //
        btnFindBarcode.BackColor = Color.FromArgb(71, 85, 105);
        btnFindBarcode.Cursor = Cursors.Hand;
        btnFindBarcode.Dock = DockStyle.Fill;
        btnFindBarcode.FlatAppearance.BorderSize = 0;
        btnFindBarcode.FlatStyle = FlatStyle.Flat;
        btnFindBarcode.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnFindBarcode.ForeColor = Color.White;
        btnFindBarcode.Margin = new Padding(0, 3, 0, 3);
        btnFindBarcode.Name = "btnFindBarcode";
        btnFindBarcode.Size = new Size(80, 28);
        btnFindBarcode.TabIndex = 1;
        btnFindBarcode.Text = "Bul";
        btnFindBarcode.UseVisualStyleBackColor = false;
        //
        // lblFilter
        //
        lblFilter.Anchor = AnchorStyles.Left;
        lblFilter.AutoSize = true;
        lblFilter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblFilter.Margin = new Padding(0, 6, 8, 6);
        lblFilter.Name = "lblFilter";
        lblFilter.TabIndex = 2;
        lblFilter.Text = "Hızlı Filtre:";
        //
        // txtFilter
        //
        txtFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtFilter.Font = new Font("Segoe UI", 9.5F);
        txtFilter.Margin = new Padding(0, 4, 0, 4);
        txtFilter.Name = "txtFilter";
        txtFilter.PlaceholderText = "Ürün adı veya barkod ile listeyi filtrele...";
        txtFilter.TabIndex = 3;
        //
        // lblProduct
        //
        lblProduct.Anchor = AnchorStyles.Left;
        lblProduct.AutoSize = true;
        lblProduct.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblProduct.Margin = new Padding(0, 6, 8, 6);
        lblProduct.Name = "lblProduct";
        lblProduct.TabIndex = 4;
        lblProduct.Text = "Aktif Ürün:";
        //
        // cmbProduct
        //
        cmbProduct.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbProduct.Font = new Font("Segoe UI", 9.5F);
        cmbProduct.FormattingEnabled = true;
        cmbProduct.Margin = new Padding(0, 4, 0, 4);
        cmbProduct.Name = "cmbProduct";
        cmbProduct.TabIndex = 5;
        //
        // pnlStockCard
        //
        pnlStockCard.BackColor = Color.FromArgb(241, 245, 249);
        pnlStockCard.BorderStyle = BorderStyle.FixedSingle;
        pnlStockCard.Controls.Add(tlpStockCard);
        pnlStockCard.Dock = DockStyle.Fill;
        pnlStockCard.Margin = new Padding(12, 0, 0, 0);
        pnlStockCard.Name = "pnlStockCard";
        pnlStockCard.Padding = new Padding(12, 8, 12, 8);
        pnlStockCard.TabIndex = 1;
        //
        // tlpStockCard
        //
        tlpStockCard.ColumnCount = 2;
        tlpStockCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpStockCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpStockCard.Controls.Add(lblSelectedProductName, 0, 0);
        tlpStockCard.Controls.Add(lblCurrentStockTitle, 0, 1);
        tlpStockCard.Controls.Add(lblMinStockTitle, 1, 1);
        tlpStockCard.Controls.Add(lblCurrentStockValue, 0, 2);
        tlpStockCard.Controls.Add(lblMinStockValue, 1, 2);
        tlpStockCard.Controls.Add(lblStockStatusBadge, 0, 3);
        tlpStockCard.Dock = DockStyle.Fill;
        tlpStockCard.Name = "tlpStockCard";
        tlpStockCard.RowCount = 4;
        tlpStockCard.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpStockCard.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpStockCard.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpStockCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpStockCard.TabIndex = 0;
        //
        // lblSelectedProductName
        //
        lblSelectedProductName.AutoEllipsis = true;
        tlpStockCard.SetColumnSpan(lblSelectedProductName, 2);
        lblSelectedProductName.Dock = DockStyle.Fill;
        lblSelectedProductName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblSelectedProductName.ForeColor = Color.FromArgb(15, 23, 42);
        lblSelectedProductName.Margin = new Padding(0, 0, 0, 6);
        lblSelectedProductName.Name = "lblSelectedProductName";
        lblSelectedProductName.TabIndex = 0;
        lblSelectedProductName.Text = "Ürün seçilmedi";
        //
        // lblCurrentStockTitle
        //
        lblCurrentStockTitle.AutoSize = true;
        lblCurrentStockTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblCurrentStockTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblCurrentStockTitle.Margin = new Padding(0, 0, 6, 2);
        lblCurrentStockTitle.Name = "lblCurrentStockTitle";
        lblCurrentStockTitle.TabIndex = 1;
        lblCurrentStockTitle.Text = "Mevcut Stok";
        //
        // lblMinStockTitle
        //
        lblMinStockTitle.AutoSize = true;
        lblMinStockTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblMinStockTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblMinStockTitle.Margin = new Padding(6, 0, 0, 2);
        lblMinStockTitle.Name = "lblMinStockTitle";
        lblMinStockTitle.TabIndex = 2;
        lblMinStockTitle.Text = "Kritik Eşik";
        //
        // lblCurrentStockValue
        //
        lblCurrentStockValue.AutoSize = true;
        lblCurrentStockValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblCurrentStockValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblCurrentStockValue.Margin = new Padding(0, 0, 6, 4);
        lblCurrentStockValue.Name = "lblCurrentStockValue";
        lblCurrentStockValue.TabIndex = 3;
        lblCurrentStockValue.Text = "-";
        //
        // lblMinStockValue
        //
        lblMinStockValue.AutoSize = true;
        lblMinStockValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblMinStockValue.ForeColor = Color.FromArgb(51, 65, 85);
        lblMinStockValue.Margin = new Padding(6, 0, 0, 4);
        lblMinStockValue.Name = "lblMinStockValue";
        lblMinStockValue.TabIndex = 4;
        lblMinStockValue.Text = "-";
        //
        // lblStockStatusBadge
        //
        lblStockStatusBadge.AutoSize = true;
        tlpStockCard.SetColumnSpan(lblStockStatusBadge, 2);
        lblStockStatusBadge.Dock = DockStyle.Fill;
        lblStockStatusBadge.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
        lblStockStatusBadge.ForeColor = Color.FromArgb(71, 85, 105);
        lblStockStatusBadge.Margin = new Padding(0, 2, 0, 0);
        lblStockStatusBadge.Name = "lblStockStatusBadge";
        lblStockStatusBadge.TabIndex = 5;
        lblStockStatusBadge.Text = "İşlem yapmak için ürün seçiniz.";
        //
        // tabOperations
        //
        tabOperations.Controls.Add(tpStockIn);
        tabOperations.Controls.Add(tpStockAdjust);
        tabOperations.Dock = DockStyle.Fill;
        tabOperations.Font = new Font("Segoe UI", 9.5F);
        tabOperations.Margin = new Padding(0, 0, 0, 10);
        tabOperations.Name = "tabOperations";
        tabOperations.SelectedIndex = 0;
        tabOperations.TabIndex = 1;
        //
        // tpStockIn
        //
        tpStockIn.BackColor = Color.White;
        tpStockIn.Controls.Add(tlpStockIn);
        tpStockIn.Name = "tpStockIn";
        tpStockIn.Padding = new Padding(14);
        tpStockIn.TabIndex = 0;
        tpStockIn.Text = "Mal Kabul / Stok Girişi (+)";
        //
        // tlpStockIn
        //
        tlpStockIn.ColumnCount = 3;
        tlpStockIn.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        tlpStockIn.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpStockIn.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 195F));
        tlpStockIn.Controls.Add(lblAddQuantity, 0, 0);
        tlpStockIn.Controls.Add(nudAddQuantity, 1, 0);
        tlpStockIn.Controls.Add(lblAddNote, 0, 1);
        tlpStockIn.Controls.Add(txtAddNote, 1, 1);
        tlpStockIn.Controls.Add(btnSaveStockIn, 2, 1);
        tlpStockIn.Dock = DockStyle.Fill;
        tlpStockIn.Name = "tlpStockIn";
        tlpStockIn.RowCount = 2;
        tlpStockIn.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpStockIn.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpStockIn.TabIndex = 0;
        //
        // lblAddQuantity
        //
        lblAddQuantity.Anchor = AnchorStyles.Left;
        lblAddQuantity.AutoSize = true;
        lblAddQuantity.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblAddQuantity.Margin = new Padding(0, 8, 8, 8);
        lblAddQuantity.Name = "lblAddQuantity";
        lblAddQuantity.TabIndex = 0;
        lblAddQuantity.Text = "Gelen Adet:";
        //
        // nudAddQuantity
        //
        nudAddQuantity.Anchor = AnchorStyles.Left;
        nudAddQuantity.Font = new Font("Segoe UI", 10F);
        nudAddQuantity.Margin = new Padding(0, 6, 0, 6);
        nudAddQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        nudAddQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudAddQuantity.Name = "nudAddQuantity";
        nudAddQuantity.Size = new Size(160, 25);
        nudAddQuantity.TabIndex = 1;
        nudAddQuantity.TextAlign = HorizontalAlignment.Right;
        nudAddQuantity.ThousandsSeparator = true;
        nudAddQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
        //
        // lblAddNote
        //
        lblAddNote.Anchor = AnchorStyles.Left;
        lblAddNote.AutoSize = true;
        lblAddNote.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblAddNote.Margin = new Padding(0, 8, 8, 8);
        lblAddNote.Name = "lblAddNote";
        lblAddNote.TabIndex = 2;
        lblAddNote.Text = "İrsaliye / Not:";
        //
        // txtAddNote
        //
        txtAddNote.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtAddNote.Font = new Font("Segoe UI", 9.5F);
        txtAddNote.Margin = new Padding(0, 6, 10, 6);
        txtAddNote.MaxLength = 250;
        txtAddNote.Name = "txtAddNote";
        txtAddNote.PlaceholderText = "Tedarikçi irsaliye numarası veya açıklama (opsiyonel)...";
        txtAddNote.TabIndex = 3;
        //
        // btnSaveStockIn
        //
        btnSaveStockIn.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnSaveStockIn.BackColor = Color.FromArgb(22, 163, 74);
        btnSaveStockIn.Cursor = Cursors.Hand;
        btnSaveStockIn.FlatAppearance.BorderSize = 0;
        btnSaveStockIn.FlatStyle = FlatStyle.Flat;
        btnSaveStockIn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSaveStockIn.ForeColor = Color.White;
        btnSaveStockIn.Margin = new Padding(0, 4, 0, 4);
        btnSaveStockIn.Name = "btnSaveStockIn";
        btnSaveStockIn.Size = new Size(195, 34);
        btnSaveStockIn.TabIndex = 4;
        btnSaveStockIn.Text = "Stok Girişini Kaydet";
        btnSaveStockIn.UseVisualStyleBackColor = false;
        //
        // tpStockAdjust
        //
        tpStockAdjust.BackColor = Color.White;
        tpStockAdjust.Controls.Add(tlpStockAdjust);
        tpStockAdjust.Name = "tpStockAdjust";
        tpStockAdjust.Padding = new Padding(14);
        tpStockAdjust.TabIndex = 1;
        tpStockAdjust.Text = "Sayım Düzeltmesi / Fire (+/-)";
        //
        // tlpStockAdjust
        //
        tlpStockAdjust.ColumnCount = 3;
        tlpStockAdjust.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        tlpStockAdjust.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpStockAdjust.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 195F));
        tlpStockAdjust.Controls.Add(lblAdjustDirection, 0, 0);
        tlpStockAdjust.Controls.Add(flpAdjustDirection, 1, 0);
        tlpStockAdjust.Controls.Add(lblAdjustQuantity, 0, 1);
        tlpStockAdjust.Controls.Add(nudAdjustQuantity, 1, 1);
        tlpStockAdjust.Controls.Add(lblAdjustReason, 0, 2);
        tlpStockAdjust.Controls.Add(txtAdjustReason, 1, 2);
        tlpStockAdjust.Controls.Add(btnSaveAdjustment, 2, 2);
        tlpStockAdjust.Dock = DockStyle.Fill;
        tlpStockAdjust.Name = "tlpStockAdjust";
        tlpStockAdjust.RowCount = 3;
        tlpStockAdjust.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpStockAdjust.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpStockAdjust.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpStockAdjust.TabIndex = 0;
        //
        // lblAdjustDirection
        //
        lblAdjustDirection.Anchor = AnchorStyles.Left;
        lblAdjustDirection.AutoSize = true;
        lblAdjustDirection.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblAdjustDirection.Margin = new Padding(0, 6, 8, 6);
        lblAdjustDirection.Name = "lblAdjustDirection";
        lblAdjustDirection.TabIndex = 0;
        lblAdjustDirection.Text = "Düzeltme Yönü:";
        //
        // flpAdjustDirection
        //
        flpAdjustDirection.AutoSize = true;
        flpAdjustDirection.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpStockAdjust.SetColumnSpan(flpAdjustDirection, 2);
        flpAdjustDirection.Controls.Add(rbDecrease);
        flpAdjustDirection.Controls.Add(rbIncrease);
        flpAdjustDirection.Dock = DockStyle.Fill;
        flpAdjustDirection.Margin = new Padding(0, 2, 0, 2);
        flpAdjustDirection.Name = "flpAdjustDirection";
        flpAdjustDirection.TabIndex = 1;
        //
        // rbDecrease
        //
        rbDecrease.AutoSize = true;
        rbDecrease.Checked = true;
        rbDecrease.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        rbDecrease.ForeColor = Color.FromArgb(185, 28, 28);
        rbDecrease.Margin = new Padding(0, 3, 20, 3);
        rbDecrease.Name = "rbDecrease";
        rbDecrease.TabIndex = 0;
        rbDecrease.TabStop = true;
        rbDecrease.Text = "Stok Azalt / Fire (-)";
        rbDecrease.UseVisualStyleBackColor = true;
        //
        // rbIncrease
        //
        rbIncrease.AutoSize = true;
        rbIncrease.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        rbIncrease.ForeColor = Color.FromArgb(21, 128, 61);
        rbIncrease.Margin = new Padding(0, 3, 0, 3);
        rbIncrease.Name = "rbIncrease";
        rbIncrease.TabIndex = 1;
        rbIncrease.Text = "Sayım Fazlası Ekle (+)";
        rbIncrease.UseVisualStyleBackColor = true;
        //
        // lblAdjustQuantity
        //
        lblAdjustQuantity.Anchor = AnchorStyles.Left;
        lblAdjustQuantity.AutoSize = true;
        lblAdjustQuantity.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblAdjustQuantity.Margin = new Padding(0, 6, 8, 6);
        lblAdjustQuantity.Name = "lblAdjustQuantity";
        lblAdjustQuantity.TabIndex = 2;
        lblAdjustQuantity.Text = "Adet:";
        //
        // nudAdjustQuantity
        //
        nudAdjustQuantity.Anchor = AnchorStyles.Left;
        nudAdjustQuantity.Font = new Font("Segoe UI", 10F);
        nudAdjustQuantity.Margin = new Padding(0, 4, 0, 4);
        nudAdjustQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        nudAdjustQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudAdjustQuantity.Name = "nudAdjustQuantity";
        nudAdjustQuantity.Size = new Size(160, 25);
        nudAdjustQuantity.TabIndex = 3;
        nudAdjustQuantity.TextAlign = HorizontalAlignment.Right;
        nudAdjustQuantity.ThousandsSeparator = true;
        nudAdjustQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
        //
        // lblAdjustReason
        //
        lblAdjustReason.Anchor = AnchorStyles.Left;
        lblAdjustReason.AutoSize = true;
        lblAdjustReason.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblAdjustReason.Margin = new Padding(0, 6, 8, 6);
        lblAdjustReason.Name = "lblAdjustReason";
        lblAdjustReason.TabIndex = 4;
        lblAdjustReason.Text = "Düzeltme Nedeni:";
        //
        // txtAdjustReason
        //
        txtAdjustReason.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtAdjustReason.Font = new Font("Segoe UI", 9.5F);
        txtAdjustReason.Margin = new Padding(0, 5, 10, 5);
        txtAdjustReason.MaxLength = 250;
        txtAdjustReason.Name = "txtAdjustReason";
        txtAdjustReason.PlaceholderText = "Zorunlu: Fire, hasarlı ürün veya sayım farkı açıklaması...";
        txtAdjustReason.TabIndex = 5;
        //
        // btnSaveAdjustment
        //
        btnSaveAdjustment.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnSaveAdjustment.BackColor = Color.FromArgb(37, 99, 235);
        btnSaveAdjustment.Cursor = Cursors.Hand;
        btnSaveAdjustment.FlatAppearance.BorderSize = 0;
        btnSaveAdjustment.FlatStyle = FlatStyle.Flat;
        btnSaveAdjustment.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSaveAdjustment.ForeColor = Color.White;
        btnSaveAdjustment.Margin = new Padding(0, 3, 0, 3);
        btnSaveAdjustment.Name = "btnSaveAdjustment";
        btnSaveAdjustment.Size = new Size(195, 34);
        btnSaveAdjustment.TabIndex = 6;
        btnSaveAdjustment.Text = "Düzeltmeyi Kaydet";
        btnSaveAdjustment.UseVisualStyleBackColor = false;
        //
        // pnlMovements
        //
        pnlMovements.BackColor = Color.White;
        pnlMovements.BorderStyle = BorderStyle.FixedSingle;
        pnlMovements.Controls.Add(dgvMovements);
        pnlMovements.Controls.Add(lblMovementsTitle);
        pnlMovements.Dock = DockStyle.Fill;
        pnlMovements.Margin = new Padding(0);
        pnlMovements.Name = "pnlMovements";
        pnlMovements.Padding = new Padding(10);
        pnlMovements.TabIndex = 2;
        //
        // lblMovementsTitle
        //
        lblMovementsTitle.Dock = DockStyle.Top;
        lblMovementsTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblMovementsTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblMovementsTitle.Height = 28;
        lblMovementsTitle.Name = "lblMovementsTitle";
        lblMovementsTitle.TabIndex = 0;
        lblMovementsTitle.Text = "Son 50 Stok Hareketi";
        lblMovementsTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // dgvMovements
        //
        dgvMovements.AllowUserToAddRows = false;
        dgvMovements.AllowUserToDeleteRows = false;
        dgvMovements.AutoGenerateColumns = false;
        dgvMovements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvMovements.BackgroundColor = Color.White;
        dgvMovements.BorderStyle = BorderStyle.FixedSingle;
        dgvMovements.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvMovements.Columns.AddRange(colCreatedAt, colMovementType, colQuantityChange, colReferenceId, colNote);
        dgvMovements.Dock = DockStyle.Fill;
        dgvMovements.MultiSelect = false;
        dgvMovements.Name = "dgvMovements";
        dgvMovements.ReadOnly = true;
        dgvMovements.RowHeadersVisible = false;
        dgvMovements.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvMovements.TabIndex = 1;
        //
        // colCreatedAt
        //
        colCreatedAt.DataPropertyName = "CreatedAt";
        dateCellStyle.Format = "dd.MM.yyyy HH:mm";
        colCreatedAt.DefaultCellStyle = dateCellStyle;
        colCreatedAt.FillWeight = 105F;
        colCreatedAt.HeaderText = "Tarih";
        colCreatedAt.Name = "colCreatedAt";
        colCreatedAt.ReadOnly = true;
        //
        // colMovementType
        //
        colMovementType.DataPropertyName = "MovementType";
        colMovementType.FillWeight = 115F;
        colMovementType.HeaderText = "Hareket Tipi";
        colMovementType.Name = "colMovementType";
        colMovementType.ReadOnly = true;
        //
        // colQuantityChange
        //
        colQuantityChange.DataPropertyName = "QuantityChange";
        quantityChangeCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colQuantityChange.DefaultCellStyle = quantityChangeCellStyle;
        colQuantityChange.FillWeight = 90F;
        colQuantityChange.HeaderText = "Miktar Değişimi";
        colQuantityChange.Name = "colQuantityChange";
        colQuantityChange.ReadOnly = true;
        //
        // colReferenceId
        //
        colReferenceId.DataPropertyName = "ReferenceId";
        referenceCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colReferenceId.DefaultCellStyle = referenceCellStyle;
        colReferenceId.FillWeight = 75F;
        colReferenceId.HeaderText = "Referans";
        colReferenceId.Name = "colReferenceId";
        colReferenceId.ReadOnly = true;
        //
        // colNote
        //
        colNote.DataPropertyName = "Note";
        colNote.FillWeight = 215F;
        colNote.HeaderText = "Açıklama";
        colNote.Name = "colNote";
        colNote.ReadOnly = true;
        //
        // lblStatus
        //
        lblStatus.BackColor = Color.FromArgb(241, 245, 249);
        lblStatus.Dock = DockStyle.Bottom;
        lblStatus.Font = new Font("Segoe UI", 9F);
        lblStatus.ForeColor = Color.FromArgb(51, 65, 85);
        lblStatus.Height = 28;
        lblStatus.Name = "lblStatus";
        lblStatus.Padding = new Padding(8, 0, 8, 0);
        lblStatus.TabIndex = 1;
        lblStatus.Text = "Stok girişi veya sayım düzeltmesi için ürün seçiniz.";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        //
        // StockEntryForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(980, 640);
        Controls.Add(tlpMain);
        Controls.Add(lblStatus);
        Name = "StockEntryForm";
        Text = "Stok Girişi ve Sayım Düzeltmesi";
        tlpMain.ResumeLayout(false);
        tlpMain.PerformLayout();
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        tlpTop.ResumeLayout(false);
        tlpTop.PerformLayout();
        tlpProductSelector.ResumeLayout(false);
        tlpProductSelector.PerformLayout();
        tlpBarcodeRow.ResumeLayout(false);
        tlpBarcodeRow.PerformLayout();
        pnlStockCard.ResumeLayout(false);
        tlpStockCard.ResumeLayout(false);
        tlpStockCard.PerformLayout();
        tabOperations.ResumeLayout(false);
        tpStockIn.ResumeLayout(false);
        tlpStockIn.ResumeLayout(false);
        tlpStockIn.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudAddQuantity).EndInit();
        tpStockAdjust.ResumeLayout(false);
        tlpStockAdjust.ResumeLayout(false);
        tlpStockAdjust.PerformLayout();
        flpAdjustDirection.ResumeLayout(false);
        flpAdjustDirection.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudAdjustQuantity).EndInit();
        pnlMovements.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvMovements).EndInit();
        ResumeLayout(false);
    }
}
