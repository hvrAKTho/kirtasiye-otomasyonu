using Kirtasiye.Core.Entities;
using Kirtasiye.Core.Exceptions;
using Kirtasiye.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Kirtasiye.UI.Forms;

public partial class ProductListForm : Form
{
    private static readonly Color SoftDeleteButtonColor = Color.FromArgb(220, 38, 38);
    private static readonly Color PermanentDeleteButtonColor = Color.FromArgb(153, 27, 27);

    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IStockAlertService _stockAlertService;
    private readonly IServiceProvider _serviceProvider;
    private readonly Font _italicRowFont;
    private bool _isInitializing = true;
    private int _loadVersion;

    public ProductListForm(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IStockAlertService stockAlertService,
        IServiceProvider serviceProvider)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
        _stockAlertService = stockAlertService ?? throw new ArgumentNullException(nameof(stockAlertService));
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));

        InitializeComponent();

        _italicRowFont = new Font(dgvProducts.Font, FontStyle.Italic);

        Load += ProductListForm_Load;
        FormClosed += ProductListForm_FormClosed;
        txtSearch.TextChanged += FilterChanged;
        cmbCategory.SelectedIndexChanged += FilterChanged;
        chkLowStock.CheckedChanged += FilterChanged;
        chkShowInactive.CheckedChanged += FilterChanged;
        dgvProducts.SelectionChanged += DgvProducts_SelectionChanged;
        dgvProducts.CellFormatting += DgvProducts_CellFormatting;
        dgvProducts.RowPrePaint += DgvProducts_RowPrePaint;
        dgvProducts.CellDoubleClick += DgvProducts_CellDoubleClick;
        btnAdd.Click += BtnAdd_Click;
        btnEdit.Click += BtnEdit_Click;
        btnDeactivate.Click += BtnDeactivate_Click;
        btnActivate.Click += BtnActivate_Click;
        btnCategories.Click += BtnCategories_Click;
    }

    public void SetInitialLowStockOnly(bool lowStockOnly)
    {
        chkLowStock.Checked = lowStockOnly;
    }

    private async void ProductListForm_Load(object? sender, EventArgs e)
    {
        _isInitializing = true;
        try
        {
            await LoadCategoriesAsync();
        }
        finally
        {
            _isInitializing = false;
        }

        await LoadProductsAsync();
    }

    private void ProductListForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _italicRowFont.Dispose();
    }

    private async void FilterChanged(object? sender, EventArgs e)
    {
        if (_isInitializing)
        {
            return;
        }

        await LoadProductsAsync();
    }

    private void DgvProducts_SelectionChanged(object? sender, EventArgs e)
    {
        UpdateActionButtons();
    }

    private void DgvProducts_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvProducts.Columns[e.ColumnIndex].Name != colIsActive.Name)
        {
            return;
        }

        if (e.Value is bool isActive)
        {
            e.Value = isActive ? "Aktif" : "Pasif";
            e.FormattingApplied = true;
        }
    }

    private async Task LoadCategoriesAsync()
    {
        var previousCategoryId = (cmbCategory.SelectedItem as CategoryFilterItem)?.Id;

        var categories = await _categoryRepository.GetAllAsync(includeInactive: false);
        var items = new List<CategoryFilterItem>(categories.Count + 1)
        {
            new(null, "Tüm Kategoriler")
        };

        foreach (var category in categories)
        {
            items.Add(new CategoryFilterItem(category.Id, $"{category.Name} ({category.ActiveProductCount})"));
        }

        cmbCategory.DisplayMember = nameof(CategoryFilterItem.Name);
        cmbCategory.ValueMember = nameof(CategoryFilterItem.Id);
        cmbCategory.DataSource = items;

        if (previousCategoryId.HasValue)
        {
            var matchIndex = items.FindIndex(x => x.Id == previousCategoryId.Value);
            cmbCategory.SelectedIndex = matchIndex >= 0 ? matchIndex : 0;
        }
        else
        {
            cmbCategory.SelectedIndex = 0;
        }
    }

    private async Task LoadProductsAsync()
    {
        var currentVersion = Interlocked.Increment(ref _loadVersion);

        try
        {
            var keyword = txtSearch.Text;
            var selectedCategoryId = (cmbCategory.SelectedItem as CategoryFilterItem)?.Id;
            var onlyLowStock = chkLowStock.Checked;
            var includeInactive = chkShowInactive.Checked;

            var products = await _productRepository.SearchAsync(
                keyword,
                selectedCategoryId,
                onlyLowStock,
                includeInactive);

            if (currentVersion != _loadVersion || IsDisposed)
            {
                return;
            }

            var list = products.ToList();
            dgvProducts.DataSource = list;

            var lowStockCount = list.Count(p => p.IsActive && p.StockQuantity <= p.MinStockLevel);
            var passiveCount = list.Count(p => !p.IsActive);

            lblSummary.Text = includeInactive
                ? $"Toplam {list.Count} ürün listeleniyor. Kritik stokta olan (aktif): {lowStockCount} ürün. Pasif: {passiveCount} ürün."
                : $"Toplam {list.Count} ürün listeleniyor. Kritik stokta olan: {lowStockCount} ürün.";

            UpdateActionButtons();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Ürünler yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DgvProducts_RowPrePaint(object? sender, DataGridViewRowPrePaintEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvProducts.Rows.Count)
        {
            return;
        }

        var row = dgvProducts.Rows[e.RowIndex];
        if (row.DataBoundItem is not Product product)
        {
            return;
        }

        if (!product.IsActive)
        {
            row.DefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            row.DefaultCellStyle.ForeColor = Color.FromArgb(100, 116, 139);
            row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(100, 116, 139);
            row.DefaultCellStyle.SelectionForeColor = Color.White;
            row.DefaultCellStyle.Font = _italicRowFont;
        }
        else if (product.StockQuantity <= product.MinStockLevel)
        {
            row.DefaultCellStyle.BackColor = Color.MistyRose;
            row.DefaultCellStyle.ForeColor = Color.DarkRed;
            row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 38, 38);
            row.DefaultCellStyle.SelectionForeColor = Color.White;
            row.DefaultCellStyle.Font = dgvProducts.DefaultCellStyle.Font;
        }
        else
        {
            row.DefaultCellStyle.BackColor = dgvProducts.DefaultCellStyle.BackColor;
            row.DefaultCellStyle.ForeColor = dgvProducts.DefaultCellStyle.ForeColor;
            row.DefaultCellStyle.SelectionBackColor = dgvProducts.DefaultCellStyle.SelectionBackColor;
            row.DefaultCellStyle.SelectionForeColor = dgvProducts.DefaultCellStyle.SelectionForeColor;
            row.DefaultCellStyle.Font = dgvProducts.DefaultCellStyle.Font;
        }
    }

    private async void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var editForm = _serviceProvider.GetRequiredService<ProductEditForm>();
        editForm.ConfigureForNew();

        if (editForm.ShowDialog(this) == DialogResult.OK)
        {
            await RefreshCategoriesAndProductsAsync();
            _stockAlertService.NotifyStockChanged();
        }
    }

    private async void BtnEdit_Click(object? sender, EventArgs e)
    {
        await EditSelectedProductAsync();
    }

    private async void DgvProducts_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            await EditSelectedProductAsync();
        }
    }

    private async Task EditSelectedProductAsync()
    {
        var selected = GetSelectedProduct();
        if (selected is null)
        {
            MessageBox.Show(this, "Lütfen düzenlenecek ürünü seçiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var editForm = _serviceProvider.GetRequiredService<ProductEditForm>();
        editForm.ConfigureForEdit(selected);

        if (editForm.ShowDialog(this) == DialogResult.OK)
        {
            await RefreshCategoriesAndProductsAsync();
            _stockAlertService.NotifyStockChanged();
        }
    }

    private async void BtnDeactivate_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedProduct();
        if (selected is null)
        {
            MessageBox.Show(this, "Lütfen işlem yapılacak ürünü seçiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (selected.IsActive)
        {
            var confirm = MessageBox.Show(
                this,
                $"'{selected.Name}' ({selected.Barcode}) ürününü pasife almak istediğinize emin misiniz?\nPasife alınan ürünler satış ve listelerde görünmez.",
                "Ürün Pasife Alma Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                await _productRepository.DeactivateAsync(selected.Id);
                await RefreshCategoriesAndProductsAsync();
                _stockAlertService.NotifyStockChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Ürün pasife alınırken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return;
        }

        // Seçili ürün pasif: Kalıcı Silme (Hard-Delete) akışı
        var permanentConfirm = MessageBox.Show(
            this,
            $"'{selected.Name}' ürünü şu anda pasif durumda.\n\nBu ürünü (ve varsa stok hareket geçmişini) veritabanından KALICI OLARAK silmek istiyor musunuz? Bu işlem geri alınamaz!",
            "Kalıcı Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (permanentConfirm != DialogResult.Yes)
        {
            return;
        }

        try
        {
            await _productRepository.DeletePermanentAsync(selected.Id);
            await RefreshCategoriesAndProductsAsync();
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(this, ex.Message, "Kalıcı Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Ürün kalıcı olarak silinirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BtnActivate_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedProduct();
        if (selected is null)
        {
            MessageBox.Show(this, "Lütfen yeniden aktifleştirilecek ürünü seçiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (selected.IsActive)
        {
            MessageBox.Show(this, "Seçili ürün zaten aktif durumda.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            var parentCategory = await _categoryRepository.GetByIdAsync(selected.CategoryId);
            if (parentCategory is not null && !parentCategory.IsActive)
            {
                var parentChoice = MessageBox.Show(
                    this,
                    $"Bu ürünün bağlı olduğu '{parentCategory.Name}' kategorisi şu anda PASİF durumda.\n\nÜrünün aktif olabilmesi için '{parentCategory.Name}' kategorisi de yeniden aktifleştirilsin mi?\n(Hayır derseniz ürünü düzenleyip başka bir aktif kategori seçebilirsiniz)",
                    "Pasif Kategori Uyarısı",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning);

                if (parentChoice == DialogResult.Cancel)
                {
                    return;
                }

                if (parentChoice == DialogResult.Yes)
                {
                    await _productRepository.ActivateProductAsync(selected.Id, activateParentCategory: true);
                    await RefreshCategoriesAndProductsAsync();
                    _stockAlertService.NotifyStockChanged();
                    return;
                }

                using var editForm = _serviceProvider.GetRequiredService<ProductEditForm>();
                editForm.ConfigureForEdit(selected, activateOnSave: true);

                if (editForm.ShowDialog(this) == DialogResult.OK)
                {
                    await RefreshCategoriesAndProductsAsync();
                    _stockAlertService.NotifyStockChanged();
                }

                return;
            }

            var confirm = MessageBox.Show(
                this,
                $"'{selected.Name}' ({selected.Barcode}) ürününü yeniden aktifleştirmek istediğinize emin misiniz?\nMevcut stok ({selected.StockQuantity}) korunacaktır.",
                "Ürün Yeniden Aktifleştirme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            await _productRepository.ActivateProductAsync(selected.Id, activateParentCategory: false);
            await RefreshCategoriesAndProductsAsync();
            _stockAlertService.NotifyStockChanged();
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(this, ex.Message, "İşlem Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Ürün aktifleştirilirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BtnCategories_Click(object? sender, EventArgs e)
    {
        using var categoryForm = _serviceProvider.GetRequiredService<CategoryForm>();
        categoryForm.ShowDialog(this);

        await RefreshCategoriesAndProductsAsync();
    }

    private async Task RefreshCategoriesAndProductsAsync()
    {
        _isInitializing = true;
        try
        {
            await LoadCategoriesAsync();
        }
        finally
        {
            _isInitializing = false;
        }

        await LoadProductsAsync();
    }

    private Product? GetSelectedProduct()
    {
        return dgvProducts.CurrentRow?.DataBoundItem as Product;
    }

    private void UpdateActionButtons()
    {
        var selected = GetSelectedProduct();

        if (selected is null)
        {
            btnDeactivate.Enabled = false;
            btnDeactivate.Text = "Pasife Al (Sil)";
            btnDeactivate.BackColor = SoftDeleteButtonColor;
            btnActivate.Enabled = false;
            return;
        }

        if (selected.IsActive)
        {
            btnDeactivate.Enabled = true;
            btnDeactivate.Text = "Pasife Al (Sil)";
            btnDeactivate.BackColor = SoftDeleteButtonColor;
            btnActivate.Enabled = false;
        }
        else
        {
            btnDeactivate.Enabled = true;
            btnDeactivate.Text = "Kalıcı Olarak Sil";
            btnDeactivate.BackColor = PermanentDeleteButtonColor;
            btnActivate.Enabled = true;
        }
    }

    private sealed record CategoryFilterItem(int? Id, string Name);
}
