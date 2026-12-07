#nullable enable

namespace Kirtasiye.UI.Forms;

partial class ProductListForm
{
    private System.ComponentModel.IContainer? components = null;
    private Panel pnlTop = null!;
    private TableLayoutPanel tlpTop = null!;
    private FlowLayoutPanel flpFilters = null!;
    private Label lblSearch = null!;
    private TextBox txtSearch = null!;
    private Label lblCategory = null!;
    private ComboBox cmbCategory = null!;
    private CheckBox chkLowStock = null!;
    private CheckBox chkShowInactive = null!;
    private FlowLayoutPanel flpActions = null!;
    private Button btnAdd = null!;
    private Button btnEdit = null!;
    private Button btnDeactivate = null!;
    private Button btnActivate = null!;
    private Button btnCategories = null!;
    private DataGridView dgvProducts = null!;
    private DataGridViewTextBoxColumn colBarcode = null!;
    private DataGridViewTextBoxColumn colName = null!;
    private DataGridViewTextBoxColumn colCategoryName = null!;
    private DataGridViewTextBoxColumn colPurchasePrice = null!;
    private DataGridViewTextBoxColumn colSalePrice = null!;
    private DataGridViewTextBoxColumn colStockQuantity = null!;
    private DataGridViewTextBoxColumn colMinStockLevel = null!;
    private DataGridViewTextBoxColumn colIsActive = null!;
    private Label lblSummary = null!;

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
        var currencyCellStyle = new DataGridViewCellStyle();
        var saleCurrencyCellStyle = new DataGridViewCellStyle();
        var stockNumericCellStyle = new DataGridViewCellStyle();
        var minStockNumericCellStyle = new DataGridViewCellStyle();
        pnlTop = new Panel();
        tlpTop = new TableLayoutPanel();
        flpFilters = new FlowLayoutPanel();
        lblSearch = new Label();
        txtSearch = new TextBox();
        lblCategory = new Label();
        cmbCategory = new ComboBox();
        chkLowStock = new CheckBox();
        chkShowInactive = new CheckBox();
        flpActions = new FlowLayoutPanel();
        btnAdd = new Button();
        btnEdit = new Button();
        btnDeactivate = new Button();
        btnActivate = new Button();
        btnCategories = new Button();
        dgvProducts = new DataGridView();
        colBarcode = new DataGridViewTextBoxColumn();
        colName = new DataGridViewTextBoxColumn();
        colCategoryName = new DataGridViewTextBoxColumn();
        colPurchasePrice = new DataGridViewTextBoxColumn();
        colSalePrice = new DataGridViewTextBoxColumn();
        colStockQuantity = new DataGridViewTextBoxColumn();
        colMinStockLevel = new DataGridViewTextBoxColumn();
        colIsActive = new DataGridViewTextBoxColumn();
        lblSummary = new Label();
        pnlTop.SuspendLayout();
        tlpTop.SuspendLayout();
        flpFilters.SuspendLayout();
        flpActions.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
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
        pnlTop.Padding = new Padding(12);
        pnlTop.TabIndex = 0;
        //
        // tlpTop
        //
        tlpTop.AutoSize = true;
        tlpTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpTop.ColumnCount = 1;
        tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpTop.Controls.Add(flpFilters, 0, 0);
        tlpTop.Controls.Add(flpActions, 0, 1);
        tlpTop.Dock = DockStyle.Fill;
        tlpTop.Name = "tlpTop";
        tlpTop.RowCount = 2;
        tlpTop.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpTop.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpTop.TabIndex = 0;
        //
        // flpFilters
        //
        flpFilters.AutoSize = true;
        flpFilters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFilters.Controls.Add(lblSearch);
        flpFilters.Controls.Add(txtSearch);
        flpFilters.Controls.Add(lblCategory);
        flpFilters.Controls.Add(cmbCategory);
        flpFilters.Controls.Add(chkLowStock);
        flpFilters.Controls.Add(chkShowInactive);
        flpFilters.Dock = DockStyle.Fill;
        flpFilters.Margin = new Padding(0, 0, 0, 10);
        flpFilters.Name = "flpFilters";
        flpFilters.TabIndex = 0;
        flpFilters.WrapContents = true;
        //
        // lblSearch
        //
        lblSearch.AutoSize = true;
        lblSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblSearch.Margin = new Padding(0, 6, 8, 3);
        lblSearch.Name = "lblSearch";
        lblSearch.TabIndex = 0;
        lblSearch.Text = "Ara (Barkod / Ürün Adı):";
        //
        // txtSearch
        //
        txtSearch.Font = new Font("Segoe UI", 9.5F);
        txtSearch.Margin = new Padding(0, 2, 16, 2);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Barkod veya ürün adı yazınız...";
        txtSearch.Size = new Size(240, 24);
        txtSearch.TabIndex = 1;
        //
        // lblCategory
        //
        lblCategory.AutoSize = true;
        lblCategory.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblCategory.Margin = new Padding(0, 6, 8, 3);
        lblCategory.Name = "lblCategory";
        lblCategory.TabIndex = 2;
        lblCategory.Text = "Kategori:";
        //
        // cmbCategory
        //
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.Font = new Font("Segoe UI", 9.5F);
        cmbCategory.FormattingEnabled = true;
        cmbCategory.Margin = new Padding(0, 2, 16, 2);
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new Size(190, 24);
        cmbCategory.TabIndex = 3;
        //
        // chkLowStock
        //
        chkLowStock.AutoSize = true;
        chkLowStock.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        chkLowStock.ForeColor = Color.FromArgb(185, 28, 28);
        chkLowStock.Margin = new Padding(0, 5, 16, 2);
        chkLowStock.Name = "chkLowStock";
        chkLowStock.TabIndex = 4;
        chkLowStock.Text = "Sadece Kritik Stoktakiler";
        chkLowStock.UseVisualStyleBackColor = true;
        //
        // chkShowInactive
        //
        chkShowInactive.AutoSize = true;
        chkShowInactive.Font = new Font("Segoe UI", 9.5F);
        chkShowInactive.ForeColor = Color.FromArgb(71, 85, 105);
        chkShowInactive.Margin = new Padding(0, 5, 0, 2);
        chkShowInactive.Name = "chkShowInactive";
        chkShowInactive.TabIndex = 5;
        chkShowInactive.Text = "Pasif Ürünleri Göster";
        chkShowInactive.UseVisualStyleBackColor = true;
        //
        // flpActions
        //
        flpActions.AutoSize = true;
        flpActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpActions.Controls.Add(btnAdd);
        flpActions.Controls.Add(btnEdit);
        flpActions.Controls.Add(btnDeactivate);
        flpActions.Controls.Add(btnActivate);
        flpActions.Controls.Add(btnCategories);
        flpActions.Dock = DockStyle.Fill;
        flpActions.Margin = new Padding(0);
        flpActions.Name = "flpActions";
        flpActions.TabIndex = 1;
        flpActions.WrapContents = true;
        //
        // btnAdd
        //
        btnAdd.BackColor = Color.FromArgb(22, 163, 74);
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAdd.ForeColor = Color.White;
        btnAdd.Margin = new Padding(0, 0, 8, 0);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(115, 32);
        btnAdd.TabIndex = 0;
        btnAdd.Text = "Yeni Ürün";
        btnAdd.UseVisualStyleBackColor = false;
        //
        // btnEdit
        //
        btnEdit.BackColor = Color.FromArgb(37, 99, 235);
        btnEdit.FlatAppearance.BorderSize = 0;
        btnEdit.FlatStyle = FlatStyle.Flat;
        btnEdit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnEdit.ForeColor = Color.White;
        btnEdit.Margin = new Padding(0, 0, 8, 0);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(110, 32);
        btnEdit.TabIndex = 1;
        btnEdit.Text = "Düzenle";
        btnEdit.UseVisualStyleBackColor = false;
        //
        // btnDeactivate
        //
        btnDeactivate.BackColor = Color.FromArgb(220, 38, 38);
        btnDeactivate.FlatAppearance.BorderSize = 0;
        btnDeactivate.FlatStyle = FlatStyle.Flat;
        btnDeactivate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDeactivate.ForeColor = Color.White;
        btnDeactivate.Margin = new Padding(0, 0, 8, 0);
        btnDeactivate.Name = "btnDeactivate";
        btnDeactivate.Size = new Size(155, 32);
        btnDeactivate.TabIndex = 2;
        btnDeactivate.Text = "Pasife Al (Sil)";
        btnDeactivate.UseVisualStyleBackColor = false;
        //
        // btnActivate
        //
        btnActivate.BackColor = Color.FromArgb(13, 148, 136);
        btnActivate.Enabled = false;
        btnActivate.FlatAppearance.BorderSize = 0;
        btnActivate.FlatStyle = FlatStyle.Flat;
        btnActivate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnActivate.ForeColor = Color.White;
        btnActivate.Margin = new Padding(0, 0, 8, 0);
        btnActivate.Name = "btnActivate";
        btnActivate.Size = new Size(155, 32);
        btnActivate.TabIndex = 3;
        btnActivate.Text = "Yeniden Aktifleştir";
        btnActivate.UseVisualStyleBackColor = false;
        //
        // btnCategories
        //
        btnCategories.BackColor = Color.FromArgb(71, 85, 105);
        btnCategories.FlatAppearance.BorderSize = 0;
        btnCategories.FlatStyle = FlatStyle.Flat;
        btnCategories.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnCategories.ForeColor = Color.White;
        btnCategories.Margin = new Padding(0);
        btnCategories.Name = "btnCategories";
        btnCategories.Size = new Size(125, 32);
        btnCategories.TabIndex = 4;
        btnCategories.Text = "Kategoriler";
        btnCategories.UseVisualStyleBackColor = false;
        //
        // dgvProducts
        //
        dgvProducts.AllowUserToAddRows = false;
        dgvProducts.AllowUserToDeleteRows = false;
        dgvProducts.AutoGenerateColumns = false;
        dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvProducts.BackgroundColor = Color.White;
        dgvProducts.BorderStyle = BorderStyle.FixedSingle;
        dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvProducts.Columns.AddRange(colBarcode, colName, colCategoryName, colPurchasePrice, colSalePrice, colStockQuantity, colMinStockLevel, colIsActive);
        dgvProducts.Dock = DockStyle.Fill;
        dgvProducts.MultiSelect = false;
        dgvProducts.Name = "dgvProducts";
        dgvProducts.ReadOnly = true;
        dgvProducts.RowHeadersVisible = false;
        dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvProducts.TabIndex = 1;
        //
        // colBarcode
        //
        colBarcode.DataPropertyName = "Barcode";
        colBarcode.FillWeight = 90F;
        colBarcode.HeaderText = "Barkod";
        colBarcode.Name = "colBarcode";
        colBarcode.ReadOnly = true;
        //
        // colName
        //
        colName.DataPropertyName = "Name";
        colName.FillWeight = 160F;
        colName.HeaderText = "Ürün Adı";
        colName.Name = "colName";
        colName.ReadOnly = true;
        //
        // colCategoryName
        //
        colCategoryName.DataPropertyName = "CategoryName";
        colCategoryName.FillWeight = 95F;
        colCategoryName.HeaderText = "Kategori";
        colCategoryName.Name = "colCategoryName";
        colCategoryName.ReadOnly = true;
        //
        // colPurchasePrice
        //
        colPurchasePrice.DataPropertyName = "PurchasePrice";
        currencyCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        currencyCellStyle.Format = "N2";
        colPurchasePrice.DefaultCellStyle = currencyCellStyle;
        colPurchasePrice.FillWeight = 75F;
        colPurchasePrice.HeaderText = "Alış Fiyatı";
        colPurchasePrice.Name = "colPurchasePrice";
        colPurchasePrice.ReadOnly = true;
        //
        // colSalePrice
        //
        colSalePrice.DataPropertyName = "SalePrice";
        saleCurrencyCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        saleCurrencyCellStyle.Format = "N2";
        colSalePrice.DefaultCellStyle = saleCurrencyCellStyle;
        colSalePrice.FillWeight = 75F;
        colSalePrice.HeaderText = "Satış Fiyatı";
        colSalePrice.Name = "colSalePrice";
        colSalePrice.ReadOnly = true;
        //
        // colStockQuantity
        //
        colStockQuantity.DataPropertyName = "StockQuantity";
        stockNumericCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colStockQuantity.DefaultCellStyle = stockNumericCellStyle;
        colStockQuantity.FillWeight = 70F;
        colStockQuantity.HeaderText = "Mevcut Stok";
        colStockQuantity.Name = "colStockQuantity";
        colStockQuantity.ReadOnly = true;
        //
        // colMinStockLevel
        //
        colMinStockLevel.DataPropertyName = "MinStockLevel";
        minStockNumericCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colMinStockLevel.DefaultCellStyle = minStockNumericCellStyle;
        colMinStockLevel.FillWeight = 70F;
        colMinStockLevel.HeaderText = "Kritik Eşik";
        colMinStockLevel.Name = "colMinStockLevel";
        colMinStockLevel.ReadOnly = true;
        //
        // colIsActive
        //
        colIsActive.DataPropertyName = "IsActive";
        colIsActive.FillWeight = 60F;
        colIsActive.HeaderText = "Durum";
        colIsActive.Name = "colIsActive";
        colIsActive.ReadOnly = true;
        //
        // lblSummary
        //
        lblSummary.BackColor = Color.FromArgb(241, 245, 249);
        lblSummary.Dock = DockStyle.Bottom;
        lblSummary.Font = new Font("Segoe UI", 9F);
        lblSummary.ForeColor = Color.FromArgb(51, 65, 85);
        lblSummary.Height = 28;
        lblSummary.Name = "lblSummary";
        lblSummary.Padding = new Padding(8, 0, 8, 0);
        lblSummary.TabIndex = 2;
        lblSummary.Text = "Toplam 0 ürün listeleniyor.";
        lblSummary.TextAlign = ContentAlignment.MiddleLeft;
        //
        // ProductListForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(980, 620);
        Controls.Add(dgvProducts);
        Controls.Add(lblSummary);
        Controls.Add(pnlTop);
        Name = "ProductListForm";
        Text = "Ürün Yönetimi";
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        tlpTop.ResumeLayout(false);
        tlpTop.PerformLayout();
        flpFilters.ResumeLayout(false);
        flpFilters.PerformLayout();
        flpActions.ResumeLayout(false);
        flpActions.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
