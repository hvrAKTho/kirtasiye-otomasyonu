#nullable enable

namespace Kirtasiye.UI;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private Panel pnlHeader = null!;
    private TableLayoutPanel tlpHeader = null!;
    private Label lblTitle = null!;
    private Button btnLowStockBadge = null!;
    private Label lblCurrentUser = null!;
    private Panel pnlSidebar = null!;
    private TableLayoutPanel tlpMenu = null!;
    private Label lblMenuHeader = null!;
    private Button btnMenuQuickSale = null!;
    private Button btnMenuProducts = null!;
    private Button btnMenuCategories = null!;
    private Button btnMenuStockEntry = null!;
    private Button btnMenuDailyReport = null!;
    private Button btnMenuSaleReturn = null!;
    private Panel panelContent = null!;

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
        pnlHeader = new Panel();
        tlpHeader = new TableLayoutPanel();
        lblTitle = new Label();
        btnLowStockBadge = new Button();
        lblCurrentUser = new Label();
        pnlSidebar = new Panel();
        tlpMenu = new TableLayoutPanel();
        lblMenuHeader = new Label();
        btnMenuQuickSale = new Button();
        btnMenuProducts = new Button();
        btnMenuCategories = new Button();
        btnMenuStockEntry = new Button();
        btnMenuDailyReport = new Button();
        btnMenuSaleReturn = new Button();
        panelContent = new Panel();
        pnlHeader.SuspendLayout();
        tlpHeader.SuspendLayout();
        pnlSidebar.SuspendLayout();
        tlpMenu.SuspendLayout();
        SuspendLayout();
        //
        // pnlHeader
        //
        pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
        pnlHeader.Controls.Add(tlpHeader);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Height = 60;
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(16, 8, 16, 8);
        pnlHeader.TabIndex = 0;
        //
        // tlpHeader
        //
        tlpHeader.ColumnCount = 3;
        tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpHeader.Controls.Add(lblTitle, 0, 0);
        tlpHeader.Controls.Add(btnLowStockBadge, 1, 0);
        tlpHeader.Controls.Add(lblCurrentUser, 2, 0);
        tlpHeader.Dock = DockStyle.Fill;
        tlpHeader.Name = "tlpHeader";
        tlpHeader.RowCount = 1;
        tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpHeader.TabIndex = 0;
        //
        // lblTitle
        //
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Kırtasiye Satış Otomasyonu";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // btnLowStockBadge
        //
        btnLowStockBadge.Anchor = AnchorStyles.Right;
        btnLowStockBadge.AutoSize = true;
        btnLowStockBadge.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnLowStockBadge.BackColor = Color.FromArgb(220, 38, 38);
        btnLowStockBadge.Cursor = Cursors.Hand;
        btnLowStockBadge.FlatAppearance.BorderSize = 0;
        btnLowStockBadge.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
        btnLowStockBadge.FlatStyle = FlatStyle.Flat;
        btnLowStockBadge.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLowStockBadge.ForeColor = Color.White;
        btnLowStockBadge.Margin = new Padding(8, 4, 16, 4);
        btnLowStockBadge.MinimumSize = new Size(130, 32);
        btnLowStockBadge.Name = "btnLowStockBadge";
        btnLowStockBadge.Padding = new Padding(12, 4, 12, 4);
        btnLowStockBadge.TabIndex = 1;
        btnLowStockBadge.Text = "Kritik Stok: 0";
        btnLowStockBadge.UseVisualStyleBackColor = false;
        btnLowStockBadge.Visible = false;
        //
        // lblCurrentUser
        //
        lblCurrentUser.AutoSize = true;
        lblCurrentUser.Dock = DockStyle.Fill;
        lblCurrentUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblCurrentUser.ForeColor = Color.FromArgb(226, 232, 240);
        lblCurrentUser.Name = "lblCurrentUser";
        lblCurrentUser.TabIndex = 2;
        lblCurrentUser.Text = "Kullanıcı";
        lblCurrentUser.TextAlign = ContentAlignment.MiddleRight;
        //
        // pnlSidebar
        //
        pnlSidebar.BackColor = Color.FromArgb(15, 23, 42);
        pnlSidebar.Controls.Add(tlpMenu);
        pnlSidebar.Dock = DockStyle.Left;
        pnlSidebar.Name = "pnlSidebar";
        pnlSidebar.Padding = new Padding(12, 16, 12, 16);
        pnlSidebar.TabIndex = 1;
        pnlSidebar.Width = 225;
        //
        // tlpMenu
        //
        tlpMenu.AutoSize = true;
        tlpMenu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpMenu.ColumnCount = 1;
        tlpMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpMenu.Controls.Add(lblMenuHeader, 0, 0);
        tlpMenu.Controls.Add(btnMenuQuickSale, 0, 1);
        tlpMenu.Controls.Add(btnMenuProducts, 0, 2);
        tlpMenu.Controls.Add(btnMenuCategories, 0, 3);
        tlpMenu.Controls.Add(btnMenuStockEntry, 0, 4);
        tlpMenu.Controls.Add(btnMenuDailyReport, 0, 5);
        tlpMenu.Controls.Add(btnMenuSaleReturn, 0, 6);
        tlpMenu.Dock = DockStyle.Top;
        tlpMenu.Name = "tlpMenu";
        tlpMenu.RowCount = 7;
        tlpMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpMenu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpMenu.TabIndex = 0;
        //
        // lblMenuHeader
        //
        lblMenuHeader.AutoSize = true;
        lblMenuHeader.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblMenuHeader.ForeColor = Color.FromArgb(148, 163, 184);
        lblMenuHeader.Margin = new Padding(6, 0, 0, 10);
        lblMenuHeader.Name = "lblMenuHeader";
        lblMenuHeader.TabIndex = 0;
        lblMenuHeader.Text = "İŞLEM MENÜSÜ";
        //
        // btnMenuQuickSale
        //
        btnMenuQuickSale.BackColor = Color.FromArgb(15, 23, 42);
        btnMenuQuickSale.Cursor = Cursors.Hand;
        btnMenuQuickSale.Dock = DockStyle.Fill;
        btnMenuQuickSale.FlatAppearance.BorderSize = 0;
        btnMenuQuickSale.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
        btnMenuQuickSale.FlatStyle = FlatStyle.Flat;
        btnMenuQuickSale.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnMenuQuickSale.ForeColor = Color.FromArgb(226, 232, 240);
        btnMenuQuickSale.Height = 42;
        btnMenuQuickSale.Margin = new Padding(0, 0, 0, 6);
        btnMenuQuickSale.Name = "btnMenuQuickSale";
        btnMenuQuickSale.Padding = new Padding(10, 0, 0, 0);
        btnMenuQuickSale.TabIndex = 1;
        btnMenuQuickSale.Text = "Hızlı Satış";
        btnMenuQuickSale.TextAlign = ContentAlignment.MiddleLeft;
        btnMenuQuickSale.UseVisualStyleBackColor = false;
        //
        // btnMenuProducts
        //
        btnMenuProducts.BackColor = Color.FromArgb(15, 23, 42);
        btnMenuProducts.Cursor = Cursors.Hand;
        btnMenuProducts.Dock = DockStyle.Fill;
        btnMenuProducts.FlatAppearance.BorderSize = 0;
        btnMenuProducts.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
        btnMenuProducts.FlatStyle = FlatStyle.Flat;
        btnMenuProducts.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnMenuProducts.ForeColor = Color.FromArgb(226, 232, 240);
        btnMenuProducts.Height = 42;
        btnMenuProducts.Margin = new Padding(0, 0, 0, 6);
        btnMenuProducts.Name = "btnMenuProducts";
        btnMenuProducts.Padding = new Padding(10, 0, 0, 0);
        btnMenuProducts.TabIndex = 2;
        btnMenuProducts.Text = "Ürünler";
        btnMenuProducts.TextAlign = ContentAlignment.MiddleLeft;
        btnMenuProducts.UseVisualStyleBackColor = false;
        //
        // btnMenuCategories
        //
        btnMenuCategories.BackColor = Color.FromArgb(15, 23, 42);
        btnMenuCategories.Cursor = Cursors.Hand;
        btnMenuCategories.Dock = DockStyle.Fill;
        btnMenuCategories.FlatAppearance.BorderSize = 0;
        btnMenuCategories.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
        btnMenuCategories.FlatStyle = FlatStyle.Flat;
        btnMenuCategories.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnMenuCategories.ForeColor = Color.FromArgb(226, 232, 240);
        btnMenuCategories.Height = 42;
        btnMenuCategories.Margin = new Padding(0, 0, 0, 6);
        btnMenuCategories.Name = "btnMenuCategories";
        btnMenuCategories.Padding = new Padding(10, 0, 0, 0);
        btnMenuCategories.TabIndex = 3;
        btnMenuCategories.Text = "Kategoriler";
        btnMenuCategories.TextAlign = ContentAlignment.MiddleLeft;
        btnMenuCategories.UseVisualStyleBackColor = false;
        //
        // btnMenuStockEntry
        //
        btnMenuStockEntry.BackColor = Color.FromArgb(15, 23, 42);
        btnMenuStockEntry.Cursor = Cursors.Hand;
        btnMenuStockEntry.Dock = DockStyle.Fill;
        btnMenuStockEntry.FlatAppearance.BorderSize = 0;
        btnMenuStockEntry.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
        btnMenuStockEntry.FlatStyle = FlatStyle.Flat;
        btnMenuStockEntry.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnMenuStockEntry.ForeColor = Color.FromArgb(226, 232, 240);
        btnMenuStockEntry.Height = 42;
        btnMenuStockEntry.Margin = new Padding(0, 0, 0, 6);
        btnMenuStockEntry.Name = "btnMenuStockEntry";
        btnMenuStockEntry.Padding = new Padding(10, 0, 0, 0);
        btnMenuStockEntry.TabIndex = 4;
        btnMenuStockEntry.Text = "Stok Girişi";
        btnMenuStockEntry.TextAlign = ContentAlignment.MiddleLeft;
        btnMenuStockEntry.UseVisualStyleBackColor = false;
        //
        // btnMenuDailyReport
        //
        btnMenuDailyReport.BackColor = Color.FromArgb(15, 23, 42);
        btnMenuDailyReport.Cursor = Cursors.Hand;
        btnMenuDailyReport.Dock = DockStyle.Fill;
        btnMenuDailyReport.FlatAppearance.BorderSize = 0;
        btnMenuDailyReport.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
        btnMenuDailyReport.FlatStyle = FlatStyle.Flat;
        btnMenuDailyReport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnMenuDailyReport.ForeColor = Color.FromArgb(226, 232, 240);
        btnMenuDailyReport.Height = 42;
        btnMenuDailyReport.Margin = new Padding(0, 0, 0, 6);
        btnMenuDailyReport.Name = "btnMenuDailyReport";
        btnMenuDailyReport.Padding = new Padding(10, 0, 0, 0);
        btnMenuDailyReport.TabIndex = 5;
        btnMenuDailyReport.Text = "Günlük Kasa Raporu";
        btnMenuDailyReport.TextAlign = ContentAlignment.MiddleLeft;
        btnMenuDailyReport.UseVisualStyleBackColor = false;
        //
        // btnMenuSaleReturn
        //
        btnMenuSaleReturn.BackColor = Color.FromArgb(15, 23, 42);
        btnMenuSaleReturn.Cursor = Cursors.Hand;
        btnMenuSaleReturn.Dock = DockStyle.Fill;
        btnMenuSaleReturn.FlatAppearance.BorderSize = 0;
        btnMenuSaleReturn.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
        btnMenuSaleReturn.FlatStyle = FlatStyle.Flat;
        btnMenuSaleReturn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnMenuSaleReturn.ForeColor = Color.FromArgb(226, 232, 240);
        btnMenuSaleReturn.Height = 42;
        btnMenuSaleReturn.Margin = new Padding(0);
        btnMenuSaleReturn.Name = "btnMenuSaleReturn";
        btnMenuSaleReturn.Padding = new Padding(10, 0, 0, 0);
        btnMenuSaleReturn.TabIndex = 6;
        btnMenuSaleReturn.Text = "Satış İade";
        btnMenuSaleReturn.TextAlign = ContentAlignment.MiddleLeft;
        btnMenuSaleReturn.UseVisualStyleBackColor = false;
        //
        // panelContent
        //
        panelContent.BackColor = Color.FromArgb(248, 250, 252);
        panelContent.Dock = DockStyle.Fill;
        panelContent.Name = "panelContent";
        panelContent.Padding = new Padding(16);
        panelContent.TabIndex = 2;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1240, 760);
        Controls.Add(panelContent);
        Controls.Add(pnlSidebar);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(1000, 620);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Kırtasiye Satış Otomasyonu";
        pnlHeader.ResumeLayout(false);
        tlpHeader.ResumeLayout(false);
        tlpHeader.PerformLayout();
        pnlSidebar.ResumeLayout(false);
        pnlSidebar.PerformLayout();
        tlpMenu.ResumeLayout(false);
        tlpMenu.PerformLayout();
        ResumeLayout(false);
    }
}
