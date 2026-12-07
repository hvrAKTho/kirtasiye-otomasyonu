#nullable enable

namespace Kirtasiye.UI.Forms;

partial class CategoryForm
{
    private System.ComponentModel.IContainer? components = null;
    private Panel pnlTop = null!;
    private TableLayoutPanel tlpTop = null!;
    private FlowLayoutPanel flpActions = null!;
    private Label lblCategoryName = null!;
    private TextBox txtCategoryName = null!;
    private Button btnAdd = null!;
    private Button btnRename = null!;
    private Button btnDeactivate = null!;
    private Button btnActivate = null!;
    private CheckBox chkShowInactive = null!;
    private DataGridView dgvCategories = null!;
    private DataGridViewTextBoxColumn colId = null!;
    private DataGridViewTextBoxColumn colName = null!;
    private DataGridViewTextBoxColumn colVariety = null!;
    private DataGridViewTextBoxColumn colTotalStock = null!;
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
        var numericCellStyle = new DataGridViewCellStyle();
        var stockCellStyle = new DataGridViewCellStyle();
        pnlTop = new Panel();
        tlpTop = new TableLayoutPanel();
        flpActions = new FlowLayoutPanel();
        lblCategoryName = new Label();
        txtCategoryName = new TextBox();
        btnAdd = new Button();
        btnRename = new Button();
        btnDeactivate = new Button();
        btnActivate = new Button();
        chkShowInactive = new CheckBox();
        dgvCategories = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colName = new DataGridViewTextBoxColumn();
        colVariety = new DataGridViewTextBoxColumn();
        colTotalStock = new DataGridViewTextBoxColumn();
        colIsActive = new DataGridViewTextBoxColumn();
        lblSummary = new Label();
        pnlTop.SuspendLayout();
        tlpTop.SuspendLayout();
        flpActions.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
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
        tlpTop.Controls.Add(flpActions, 0, 0);
        tlpTop.Controls.Add(chkShowInactive, 0, 1);
        tlpTop.Dock = DockStyle.Fill;
        tlpTop.Name = "tlpTop";
        tlpTop.RowCount = 2;
        tlpTop.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpTop.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpTop.TabIndex = 0;
        //
        // flpActions
        //
        flpActions.AutoSize = true;
        flpActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpActions.Controls.Add(lblCategoryName);
        flpActions.Controls.Add(txtCategoryName);
        flpActions.Controls.Add(btnAdd);
        flpActions.Controls.Add(btnRename);
        flpActions.Controls.Add(btnDeactivate);
        flpActions.Controls.Add(btnActivate);
        flpActions.Dock = DockStyle.Fill;
        flpActions.Margin = new Padding(0, 0, 0, 8);
        flpActions.Name = "flpActions";
        flpActions.TabIndex = 0;
        flpActions.WrapContents = true;
        //
        // lblCategoryName
        //
        lblCategoryName.AutoSize = true;
        lblCategoryName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblCategoryName.Margin = new Padding(0, 7, 8, 3);
        lblCategoryName.Name = "lblCategoryName";
        lblCategoryName.TabIndex = 0;
        lblCategoryName.Text = "Kategori Adı:";
        //
        // txtCategoryName
        //
        txtCategoryName.Font = new Font("Segoe UI", 9.5F);
        txtCategoryName.Margin = new Padding(0, 3, 10, 3);
        txtCategoryName.Name = "txtCategoryName";
        txtCategoryName.PlaceholderText = "Örn: Kalem, Defter...";
        txtCategoryName.Size = new Size(250, 24);
        txtCategoryName.TabIndex = 1;
        //
        // btnAdd
        //
        btnAdd.BackColor = Color.FromArgb(22, 163, 74);
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAdd.ForeColor = Color.White;
        btnAdd.Margin = new Padding(0, 2, 8, 2);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(105, 30);
        btnAdd.TabIndex = 2;
        btnAdd.Text = "Yeni Ekle";
        btnAdd.UseVisualStyleBackColor = false;
        //
        // btnRename
        //
        btnRename.BackColor = Color.FromArgb(37, 99, 235);
        btnRename.FlatAppearance.BorderSize = 0;
        btnRename.FlatStyle = FlatStyle.Flat;
        btnRename.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnRename.ForeColor = Color.White;
        btnRename.Margin = new Padding(0, 2, 8, 2);
        btnRename.Name = "btnRename";
        btnRename.Size = new Size(145, 30);
        btnRename.TabIndex = 3;
        btnRename.Text = "Yeniden Adlandır";
        btnRename.UseVisualStyleBackColor = false;
        //
        // btnDeactivate
        //
        btnDeactivate.BackColor = Color.FromArgb(220, 38, 38);
        btnDeactivate.FlatAppearance.BorderSize = 0;
        btnDeactivate.FlatStyle = FlatStyle.Flat;
        btnDeactivate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDeactivate.ForeColor = Color.White;
        btnDeactivate.Margin = new Padding(0, 2, 8, 2);
        btnDeactivate.Name = "btnDeactivate";
        btnDeactivate.Size = new Size(155, 30);
        btnDeactivate.TabIndex = 4;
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
        btnActivate.Margin = new Padding(0, 2, 0, 2);
        btnActivate.Name = "btnActivate";
        btnActivate.Size = new Size(155, 30);
        btnActivate.TabIndex = 5;
        btnActivate.Text = "Yeniden Aktifleştir";
        btnActivate.UseVisualStyleBackColor = false;
        //
        // chkShowInactive
        //
        chkShowInactive.AutoSize = true;
        chkShowInactive.Font = new Font("Segoe UI", 9.5F);
        chkShowInactive.Margin = new Padding(0, 2, 0, 0);
        chkShowInactive.Name = "chkShowInactive";
        chkShowInactive.TabIndex = 1;
        chkShowInactive.Text = "Pasif Kategorileri Göster";
        chkShowInactive.UseVisualStyleBackColor = true;
        //
        // dgvCategories
        //
        dgvCategories.AllowUserToAddRows = false;
        dgvCategories.AllowUserToDeleteRows = false;
        dgvCategories.AutoGenerateColumns = false;
        dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCategories.BackgroundColor = Color.White;
        dgvCategories.BorderStyle = BorderStyle.FixedSingle;
        dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCategories.Columns.AddRange(colId, colName, colVariety, colTotalStock, colIsActive);
        dgvCategories.Dock = DockStyle.Fill;
        dgvCategories.MultiSelect = false;
        dgvCategories.Name = "dgvCategories";
        dgvCategories.ReadOnly = true;
        dgvCategories.RowHeadersVisible = false;
        dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCategories.TabIndex = 1;
        //
        // colId
        //
        colId.DataPropertyName = "Id";
        numericCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colId.DefaultCellStyle = numericCellStyle;
        colId.FillWeight = 10F;
        colId.HeaderText = "No";
        colId.Name = "colId";
        colId.ReadOnly = true;
        //
        // colName
        //
        colName.DataPropertyName = "Name";
        colName.FillWeight = 34F;
        colName.HeaderText = "Kategori Adı";
        colName.Name = "colName";
        colName.ReadOnly = true;
        //
        // colVariety
        //
        colVariety.DataPropertyName = "VarietyDisplayText";
        colVariety.FillWeight = 26F;
        colVariety.HeaderText = "Ürün Çeşidi";
        colVariety.Name = "colVariety";
        colVariety.ReadOnly = true;
        //
        // colTotalStock
        //
        colTotalStock.DataPropertyName = "TotalStockQuantity";
        stockCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colTotalStock.DefaultCellStyle = stockCellStyle;
        colTotalStock.FillWeight = 16F;
        colTotalStock.HeaderText = "Toplam Stok";
        colTotalStock.Name = "colTotalStock";
        colTotalStock.ReadOnly = true;
        //
        // colIsActive
        //
        colIsActive.DataPropertyName = "IsActive";
        colIsActive.FillWeight = 14F;
        colIsActive.HeaderText = "Durum";
        colIsActive.Name = "colIsActive";
        colIsActive.ReadOnly = true;
        //
        // lblSummary
        //
        lblSummary.BackColor = Color.FromArgb(241, 245, 249);
        lblSummary.Dock = DockStyle.Bottom;
        lblSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSummary.ForeColor = Color.FromArgb(51, 65, 85);
        lblSummary.Height = 28;
        lblSummary.Name = "lblSummary";
        lblSummary.Padding = new Padding(8, 0, 8, 0);
        lblSummary.TabIndex = 2;
        lblSummary.Text = "Toplam 0 aktif kategori | 0 çeşit aktif ürün";
        lblSummary.TextAlign = ContentAlignment.MiddleLeft;
        //
        // CategoryForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(920, 500);
        Controls.Add(dgvCategories);
        Controls.Add(lblSummary);
        Controls.Add(pnlTop);
        MinimumSize = new Size(680, 420);
        Name = "CategoryForm";
        Padding = new Padding(8);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Kategori Yönetimi";
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        tlpTop.ResumeLayout(false);
        tlpTop.PerformLayout();
        flpActions.ResumeLayout(false);
        flpActions.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
