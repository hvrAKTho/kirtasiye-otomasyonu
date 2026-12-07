#nullable enable

namespace Kirtasiye.UI.Forms;

partial class ProductEditForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel tlpMain = null!;
    private Label lblBarcode = null!;
    private TextBox txtBarcode = null!;
    private Label lblName = null!;
    private TextBox txtName = null!;
    private Label lblCategory = null!;
    private TableLayoutPanel tlpCategoryRow = null!;
    private ComboBox cmbCategory = null!;
    private Button btnAddCategory = null!;
    private Label lblPurchasePrice = null!;
    private NumericUpDown nudPurchasePrice = null!;
    private Label lblSalePrice = null!;
    private NumericUpDown nudSalePrice = null!;
    private Label lblMarginInfo = null!;
    private Label lblMinStockLevel = null!;
    private NumericUpDown nudMinStockLevel = null!;
    private Label lblInitialStock = null!;
    private NumericUpDown nudInitialStock = null!;
    private Label lblStockInfo = null!;
    private FlowLayoutPanel flpButtons = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;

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
        tlpMain = new TableLayoutPanel();
        lblBarcode = new Label();
        txtBarcode = new TextBox();
        lblName = new Label();
        txtName = new TextBox();
        lblCategory = new Label();
        tlpCategoryRow = new TableLayoutPanel();
        cmbCategory = new ComboBox();
        btnAddCategory = new Button();
        lblPurchasePrice = new Label();
        nudPurchasePrice = new NumericUpDown();
        lblSalePrice = new Label();
        nudSalePrice = new NumericUpDown();
        lblMarginInfo = new Label();
        lblMinStockLevel = new Label();
        nudMinStockLevel = new NumericUpDown();
        lblInitialStock = new Label();
        nudInitialStock = new NumericUpDown();
        lblStockInfo = new Label();
        flpButtons = new FlowLayoutPanel();
        btnCancel = new Button();
        btnSave = new Button();
        tlpMain.SuspendLayout();
        tlpCategoryRow.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudPurchasePrice).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudSalePrice).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudMinStockLevel).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudInitialStock).BeginInit();
        flpButtons.SuspendLayout();
        SuspendLayout();
        //
        // tlpMain
        //
        tlpMain.ColumnCount = 2;
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpMain.Controls.Add(lblBarcode, 0, 0);
        tlpMain.Controls.Add(txtBarcode, 1, 0);
        tlpMain.Controls.Add(lblName, 0, 1);
        tlpMain.Controls.Add(txtName, 1, 1);
        tlpMain.Controls.Add(lblCategory, 0, 2);
        tlpMain.Controls.Add(tlpCategoryRow, 1, 2);
        tlpMain.Controls.Add(lblPurchasePrice, 0, 3);
        tlpMain.Controls.Add(nudPurchasePrice, 1, 3);
        tlpMain.Controls.Add(lblSalePrice, 0, 4);
        tlpMain.Controls.Add(nudSalePrice, 1, 4);
        tlpMain.Controls.Add(lblMarginInfo, 0, 5);
        tlpMain.Controls.Add(lblMinStockLevel, 0, 6);
        tlpMain.Controls.Add(nudMinStockLevel, 1, 6);
        tlpMain.Controls.Add(lblInitialStock, 0, 7);
        tlpMain.Controls.Add(nudInitialStock, 1, 7);
        tlpMain.Controls.Add(lblStockInfo, 0, 8);
        tlpMain.Controls.Add(flpButtons, 0, 9);
        tlpMain.Dock = DockStyle.Fill;
        tlpMain.Name = "tlpMain";
        tlpMain.Padding = new Padding(16);
        tlpMain.RowCount = 10;
        tlpMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpMain.TabIndex = 0;
        //
        // lblBarcode
        //
        lblBarcode.Anchor = AnchorStyles.Left;
        lblBarcode.AutoSize = true;
        lblBarcode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblBarcode.Margin = new Padding(0, 8, 8, 8);
        lblBarcode.Name = "lblBarcode";
        lblBarcode.TabIndex = 0;
        lblBarcode.Text = "Barkod:";
        //
        // txtBarcode
        //
        txtBarcode.Dock = DockStyle.Fill;
        txtBarcode.Font = new Font("Segoe UI", 9.5F);
        txtBarcode.Margin = new Padding(0, 6, 0, 6);
        txtBarcode.Name = "txtBarcode";
        txtBarcode.TabIndex = 1;
        txtBarcode.Tag = "BarcodeInput";
        //
        // lblName
        //
        lblName.Anchor = AnchorStyles.Left;
        lblName.AutoSize = true;
        lblName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblName.Margin = new Padding(0, 8, 8, 8);
        lblName.Name = "lblName";
        lblName.TabIndex = 2;
        lblName.Text = "Ürün Adı:";
        //
        // txtName
        //
        txtName.Dock = DockStyle.Fill;
        txtName.Font = new Font("Segoe UI", 9.5F);
        txtName.Margin = new Padding(0, 6, 0, 6);
        txtName.Name = "txtName";
        txtName.TabIndex = 3;
        //
        // lblCategory
        //
        lblCategory.Anchor = AnchorStyles.Left;
        lblCategory.AutoSize = true;
        lblCategory.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblCategory.Margin = new Padding(0, 8, 8, 8);
        lblCategory.Name = "lblCategory";
        lblCategory.TabIndex = 4;
        lblCategory.Text = "Kategori:";
        //
        // tlpCategoryRow
        //
        tlpCategoryRow.AutoSize = true;
        tlpCategoryRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpCategoryRow.ColumnCount = 2;
        tlpCategoryRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpCategoryRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38F));
        tlpCategoryRow.Controls.Add(cmbCategory, 0, 0);
        tlpCategoryRow.Controls.Add(btnAddCategory, 1, 0);
        tlpCategoryRow.Dock = DockStyle.Fill;
        tlpCategoryRow.Margin = new Padding(0);
        tlpCategoryRow.Name = "tlpCategoryRow";
        tlpCategoryRow.RowCount = 1;
        tlpCategoryRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpCategoryRow.TabIndex = 5;
        //
        // cmbCategory
        //
        cmbCategory.Dock = DockStyle.Fill;
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.Font = new Font("Segoe UI", 9.5F);
        cmbCategory.FormattingEnabled = true;
        cmbCategory.Margin = new Padding(0, 6, 0, 6);
        cmbCategory.Name = "cmbCategory";
        cmbCategory.TabIndex = 0;
        //
        // btnAddCategory
        //
        btnAddCategory.BackColor = Color.FromArgb(37, 99, 235);
        btnAddCategory.Cursor = Cursors.Hand;
        btnAddCategory.Dock = DockStyle.Fill;
        btnAddCategory.FlatAppearance.BorderSize = 0;
        btnAddCategory.FlatStyle = FlatStyle.Flat;
        btnAddCategory.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAddCategory.ForeColor = Color.White;
        btnAddCategory.Margin = new Padding(6, 5, 0, 5);
        btnAddCategory.Name = "btnAddCategory";
        btnAddCategory.TabIndex = 1;
        btnAddCategory.Text = "+";
        btnAddCategory.UseVisualStyleBackColor = false;
        //
        // lblPurchasePrice
        //
        lblPurchasePrice.Anchor = AnchorStyles.Left;
        lblPurchasePrice.AutoSize = true;
        lblPurchasePrice.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblPurchasePrice.Margin = new Padding(0, 8, 8, 8);
        lblPurchasePrice.Name = "lblPurchasePrice";
        lblPurchasePrice.TabIndex = 6;
        lblPurchasePrice.Text = "Alış Fiyatı (₺):";
        //
        // nudPurchasePrice
        //
        nudPurchasePrice.DecimalPlaces = 2;
        nudPurchasePrice.Dock = DockStyle.Fill;
        nudPurchasePrice.Font = new Font("Segoe UI", 9.5F);
        nudPurchasePrice.Margin = new Padding(0, 6, 0, 6);
        nudPurchasePrice.Maximum = new decimal(new int[] { 999999999, 0, 0, 131072 });
        nudPurchasePrice.Name = "nudPurchasePrice";
        nudPurchasePrice.TabIndex = 7;
        nudPurchasePrice.TextAlign = HorizontalAlignment.Right;
        nudPurchasePrice.ThousandsSeparator = true;
        //
        // lblSalePrice
        //
        lblSalePrice.Anchor = AnchorStyles.Left;
        lblSalePrice.AutoSize = true;
        lblSalePrice.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblSalePrice.Margin = new Padding(0, 8, 8, 8);
        lblSalePrice.Name = "lblSalePrice";
        lblSalePrice.TabIndex = 8;
        lblSalePrice.Text = "Satış Fiyatı (₺):";
        //
        // nudSalePrice
        //
        nudSalePrice.DecimalPlaces = 2;
        nudSalePrice.Dock = DockStyle.Fill;
        nudSalePrice.Font = new Font("Segoe UI", 9.5F);
        nudSalePrice.Margin = new Padding(0, 6, 0, 6);
        nudSalePrice.Maximum = new decimal(new int[] { 999999999, 0, 0, 131072 });
        nudSalePrice.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
        nudSalePrice.Name = "nudSalePrice";
        nudSalePrice.TabIndex = 9;
        nudSalePrice.TextAlign = HorizontalAlignment.Right;
        nudSalePrice.ThousandsSeparator = true;
        nudSalePrice.Value = new decimal(new int[] { 100, 0, 0, 131072 });
        //
        // lblMarginInfo
        //
        lblMarginInfo.AutoSize = true;
        tlpMain.SetColumnSpan(lblMarginInfo, 2);
        lblMarginInfo.Dock = DockStyle.Fill;
        lblMarginInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblMarginInfo.ForeColor = Color.FromArgb(21, 128, 61);
        lblMarginInfo.Margin = new Padding(0, 2, 0, 8);
        lblMarginInfo.Name = "lblMarginInfo";
        lblMarginInfo.TabIndex = 10;
        lblMarginInfo.Text = "Birim Kâr: +1,00 TL";
        //
        // lblMinStockLevel
        //
        lblMinStockLevel.Anchor = AnchorStyles.Left;
        lblMinStockLevel.AutoSize = true;
        lblMinStockLevel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblMinStockLevel.Margin = new Padding(0, 8, 8, 8);
        lblMinStockLevel.Name = "lblMinStockLevel";
        lblMinStockLevel.TabIndex = 11;
        lblMinStockLevel.Text = "Kritik Stok Eşiği:";
        //
        // nudMinStockLevel
        //
        nudMinStockLevel.Dock = DockStyle.Fill;
        nudMinStockLevel.Font = new Font("Segoe UI", 9.5F);
        nudMinStockLevel.Margin = new Padding(0, 6, 0, 6);
        nudMinStockLevel.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        nudMinStockLevel.Name = "nudMinStockLevel";
        nudMinStockLevel.TabIndex = 12;
        nudMinStockLevel.TextAlign = HorizontalAlignment.Right;
        nudMinStockLevel.Value = new decimal(new int[] { 5, 0, 0, 0 });
        //
        // lblInitialStock
        //
        lblInitialStock.Anchor = AnchorStyles.Left;
        lblInitialStock.AutoSize = true;
        lblInitialStock.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblInitialStock.Margin = new Padding(0, 8, 8, 8);
        lblInitialStock.Name = "lblInitialStock";
        lblInitialStock.TabIndex = 13;
        lblInitialStock.Text = "Açılış Stoğu:";
        //
        // nudInitialStock
        //
        nudInitialStock.Dock = DockStyle.Fill;
        nudInitialStock.Font = new Font("Segoe UI", 9.5F);
        nudInitialStock.Margin = new Padding(0, 6, 0, 6);
        nudInitialStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        nudInitialStock.Name = "nudInitialStock";
        nudInitialStock.TabIndex = 14;
        nudInitialStock.TextAlign = HorizontalAlignment.Right;
        //
        // lblStockInfo
        //
        lblStockInfo.AutoSize = true;
        tlpMain.SetColumnSpan(lblStockInfo, 2);
        lblStockInfo.Dock = DockStyle.Fill;
        lblStockInfo.Font = new Font("Segoe UI", 8.75F, FontStyle.Italic);
        lblStockInfo.ForeColor = Color.FromArgb(100, 116, 139);
        lblStockInfo.Margin = new Padding(0, 8, 0, 8);
        lblStockInfo.Name = "lblStockInfo";
        lblStockInfo.TabIndex = 15;
        lblStockInfo.Text = "Açılış stoğu 0'dan büyük girilirse otomatik ilk stok girişi hareketi oluşturulur.";
        //
        // flpButtons
        //
        flpButtons.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        flpButtons.AutoSize = true;
        flpButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpMain.SetColumnSpan(flpButtons, 2);
        flpButtons.Controls.Add(btnCancel);
        flpButtons.Controls.Add(btnSave);
        flpButtons.FlowDirection = FlowDirection.RightToLeft;
        flpButtons.Margin = new Padding(0, 12, 0, 0);
        flpButtons.Name = "flpButtons";
        flpButtons.TabIndex = 16;
        //
        // btnCancel
        //
        btnCancel.BackColor = Color.FromArgb(100, 116, 139);
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnCancel.ForeColor = Color.White;
        btnCancel.Margin = new Padding(8, 0, 0, 0);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(105, 34);
        btnCancel.TabIndex = 1;
        btnCancel.Text = "İptal";
        btnCancel.UseVisualStyleBackColor = false;
        //
        // btnSave
        //
        btnSave.BackColor = Color.FromArgb(22, 163, 74);
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Margin = new Padding(0);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(120, 34);
        btnSave.TabIndex = 0;
        btnSave.Text = "Kaydet";
        btnSave.UseVisualStyleBackColor = false;
        //
        // ProductEditForm
        //
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(540, 465);
        Controls.Add(tlpMain);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ProductEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Ürün Bilgileri";
        tlpMain.ResumeLayout(false);
        tlpMain.PerformLayout();
        tlpCategoryRow.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)nudPurchasePrice).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudSalePrice).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudMinStockLevel).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudInitialStock).EndInit();
        flpButtons.ResumeLayout(false);
        ResumeLayout(false);
    }
}
