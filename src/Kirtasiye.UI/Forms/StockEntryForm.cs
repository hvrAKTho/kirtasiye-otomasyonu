using System.Globalization;
using Kirtasiye.Core.Entities;
using Kirtasiye.Core.Enums;
using Kirtasiye.Core.Exceptions;
using Kirtasiye.Core.Interfaces;

namespace Kirtasiye.UI.Forms;

public partial class StockEntryForm : Form
{
    private const int RecentMovementsLimit = 50;

    private static readonly CultureInfo TurkishCulture = CultureInfo.GetCultureInfo("tr-TR");
    private static readonly Color NeutralCardBackColor = Color.FromArgb(241, 245, 249);
    private static readonly Color NormalCardBackColor = Color.FromArgb(240, 253, 244);
    private static readonly Color CriticalCardBackColor = Color.MistyRose;
    private static readonly Color NormalStatusColor = Color.FromArgb(21, 128, 61);
    private static readonly Color CriticalStatusColor = Color.FromArgb(185, 28, 28);
    private static readonly Color NeutralStatusColor = Color.FromArgb(71, 85, 105);
    private static readonly Color PositiveQuantityColor = Color.FromArgb(21, 128, 61);
    private static readonly Color NegativeQuantityColor = Color.FromArgb(185, 28, 28);

    private readonly IProductRepository _productRepository;
    private readonly IStockService _stockService;
    private readonly Font _boldQuantityFont;

    private List<Product> _allActiveProducts = [];
    private bool _isUpdatingProductList;
    private bool _isUpdatingFilter;
    private int _movementsLoadVersion;

    public StockEntryForm(IProductRepository productRepository, IStockService stockService)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        _stockService = stockService ?? throw new ArgumentNullException(nameof(stockService));

        InitializeComponent();

        _boldQuantityFont = new Font(dgvMovements.Font, FontStyle.Bold);

        Load += StockEntryForm_Load;
        FormClosed += StockEntryForm_FormClosed;
        txtBarcode.KeyDown += TxtBarcode_KeyDown;
        btnFindBarcode.Click += BtnFindBarcode_Click;
        txtFilter.TextChanged += TxtFilter_TextChanged;
        cmbProduct.SelectedIndexChanged += CmbProduct_SelectedIndexChanged;
        btnSaveStockIn.Click += BtnSaveStockIn_Click;
        btnSaveAdjustment.Click += BtnSaveAdjustment_Click;
        dgvMovements.CellFormatting += DgvMovements_CellFormatting;
        dgvMovements.DataError += DgvMovements_DataError;
    }

    private async void StockEntryForm_Load(object? sender, EventArgs e)
    {
        await LoadActiveProductsAsync(preserveProductId: null);
        if (!IsDisposed)
        {
            txtBarcode.Focus();
        }
    }

    private void StockEntryForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _boldQuantityFont.Dispose();
    }

    private async void TxtBarcode_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
        {
            return;
        }

        e.SuppressKeyPress = true;
        e.Handled = true;
        await FindProductByBarcodeAsync();
    }

    private async void BtnFindBarcode_Click(object? sender, EventArgs e)
    {
        await FindProductByBarcodeAsync();
    }

    private async void TxtFilter_TextChanged(object? sender, EventArgs e)
    {
        if (_isUpdatingFilter)
        {
            return;
        }

        var currentProductId = GetSelectedProduct()?.Id;
        ApplyProductFilter(currentProductId);
        await LoadMovementsForSelectedProductAsync();
    }

    private async void CmbProduct_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_isUpdatingProductList)
        {
            return;
        }

        UpdateSelectedProductCard();
        await LoadMovementsForSelectedProductAsync();
    }

    private async void BtnSaveStockIn_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedProduct();
        if (selected is null)
        {
            MessageBox.Show(
                this,
                "Lütfen stok girişi yapılacak aktif bir ürün seçiniz.",
                "Ürün Seçilmedi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            cmbProduct.Focus();
            return;
        }

        var quantity = Convert.ToInt32(nudAddQuantity.Value);
        var note = txtAddNote.Text;

        SetActionButtonsEnabled(false);
        try
        {
            await _stockService.AddStockAsync(selected.Id, quantity, note);

            nudAddQuantity.Value = nudAddQuantity.Minimum;
            txtAddNote.Clear();

            await LoadActiveProductsAsync(preserveProductId: selected.Id);

            if (!IsDisposed)
            {
                lblStatus.Text = $"'{selected.Name}' ürününe +{quantity} adet stok girişi kaydedildi.";
                MessageBox.Show(
                    this,
                    $"'{selected.Name}' ürünü için +{quantity} adet stok girişi başarıyla kaydedildi.",
                    "Stok Girişi Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                txtBarcode.Focus();
            }
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(this, ex.Message, "İşlem Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Stok girişi kaydedilirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed)
            {
                SetActionButtonsEnabled(GetSelectedProduct() is not null);
            }
        }
    }

    private async void BtnSaveAdjustment_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedProduct();
        if (selected is null)
        {
            MessageBox.Show(
                this,
                "Lütfen stok düzeltmesi yapılacak aktif bir ürün seçiniz.",
                "Ürün Seçilmedi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            cmbProduct.Focus();
            return;
        }

        var quantity = Convert.ToInt32(nudAdjustQuantity.Value);
        var quantityDelta = rbDecrease.Checked ? -quantity : quantity;
        var reason = txtAdjustReason.Text.Trim();

        if (string.IsNullOrWhiteSpace(reason))
        {
            MessageBox.Show(
                this,
                "Sayım düzeltmesi veya fire işlemi için düzeltme nedeni girilmesi zorunludur.",
                "Eksik Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            txtAdjustReason.Focus();
            return;
        }

        SetActionButtonsEnabled(false);
        try
        {
            await _stockService.AdjustStockAsync(selected.Id, quantityDelta, reason);

            nudAdjustQuantity.Value = nudAdjustQuantity.Minimum;
            txtAdjustReason.Clear();

            await LoadActiveProductsAsync(preserveProductId: selected.Id);

            if (!IsDisposed)
            {
                var deltaText = quantityDelta > 0 ? $"+{quantityDelta}" : quantityDelta.ToString(CultureInfo.InvariantCulture);
                lblStatus.Text = $"'{selected.Name}' ürünü için {deltaText} adet stok düzeltmesi kaydedildi.";
                MessageBox.Show(
                    this,
                    $"'{selected.Name}' ürünü için {deltaText} adet stok düzeltmesi başarıyla kaydedildi.",
                    "Stok Düzeltmesi Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                txtBarcode.Focus();
            }
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(this, ex.Message, "İşlem Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Stok düzeltmesi kaydedilirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed)
            {
                SetActionButtonsEnabled(GetSelectedProduct() is not null);
            }
        }
    }

    private async Task FindProductByBarcodeAsync()
    {
        var barcode = txtBarcode.Text.Trim();
        if (string.IsNullOrWhiteSpace(barcode))
        {
            MessageBox.Show(
                this,
                "Lütfen barkod okutunuz veya yazınız.",
                "Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            txtBarcode.Focus();
            return;
        }

        try
        {
            var found = await _productRepository.GetByBarcodeAsync(barcode, includeInactive: true);
            if (IsDisposed)
            {
                return;
            }

            if (found is null)
            {
                MessageBox.Show(
                    this,
                    $"'{barcode}' barkoduna ait ürün bulunamadı.",
                    "Ürün Bulunamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtBarcode.Focus();
                txtBarcode.SelectAll();
                return;
            }

            if (!found.IsActive)
            {
                MessageBox.Show(
                    this,
                    $"'{found.Name}' ({found.Barcode}) ürünü pasif durumda olduğu için stok işlemi yapılamaz.",
                    "Pasif Ürün",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtBarcode.Focus();
                txtBarcode.SelectAll();
                return;
            }

            if (_allActiveProducts.All(p => p.Id != found.Id))
            {
                var activeProducts = await _productRepository.SearchAsync(
                    keyword: null,
                    categoryId: null,
                    onlyLowStock: false,
                    includeInactive: false);
                _allActiveProducts = activeProducts.ToList();
            }

            if (!string.IsNullOrEmpty(txtFilter.Text))
            {
                _isUpdatingFilter = true;
                try
                {
                    txtFilter.Clear();
                }
                finally
                {
                    _isUpdatingFilter = false;
                }
            }

            ApplyProductFilter(preferredProductId: found.Id);
            await LoadMovementsForSelectedProductAsync();

            if (!IsDisposed)
            {
                txtBarcode.Clear();
                lblStatus.Text = $"Barkod ile seçildi: {found.Barcode} - {found.Name} (Mevcut Stok: {found.StockQuantity})";

                var activeQuantityControl = tabOperations.SelectedTab == tpStockAdjust
                    ? nudAdjustQuantity
                    : nudAddQuantity;
                activeQuantityControl.Focus();
                activeQuantityControl.Select(0, activeQuantityControl.Text.Length);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Barkod sorgulanırken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task LoadActiveProductsAsync(int? preserveProductId)
    {
        try
        {
            var products = await _productRepository.SearchAsync(
                keyword: null,
                categoryId: null,
                onlyLowStock: false,
                includeInactive: false);

            if (IsDisposed)
            {
                return;
            }

            _allActiveProducts = products.ToList();
            ApplyProductFilter(preserveProductId);
            await LoadMovementsForSelectedProductAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Aktif ürünler yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            SetActionButtonsEnabled(false);
        }
    }

    private void ApplyProductFilter(int? preferredProductId)
    {
        var filterText = txtFilter.Text.Trim();
        IEnumerable<Product> filtered = _allActiveProducts;

        if (!string.IsNullOrWhiteSpace(filterText))
        {
            filtered = _allActiveProducts.Where(p =>
                ContainsIgnoreCase(p.Name, filterText) ||
                ContainsIgnoreCase(p.Barcode, filterText));
        }

        var items = filtered
            .Select(p => new ProductSelectionItem(p, $"{p.Barcode} - {p.Name} (Stok: {p.StockQuantity})"))
            .ToList();

        _isUpdatingProductList = true;
        try
        {
            cmbProduct.DataSource = null;
            cmbProduct.DisplayMember = nameof(ProductSelectionItem.DisplayText);
            cmbProduct.ValueMember = nameof(ProductSelectionItem.Id);
            cmbProduct.DataSource = items;

            if (items.Count == 0)
            {
                cmbProduct.SelectedIndex = -1;
            }
            else if (preferredProductId.HasValue)
            {
                var matchIndex = items.FindIndex(x => x.Id == preferredProductId.Value);
                cmbProduct.SelectedIndex = matchIndex >= 0 ? matchIndex : 0;
            }
            else
            {
                cmbProduct.SelectedIndex = 0;
            }
        }
        finally
        {
            _isUpdatingProductList = false;
        }

        UpdateSelectedProductCard();
    }

    private void UpdateSelectedProductCard()
    {
        var selected = GetSelectedProduct();
        if (selected is null)
        {
            pnlStockCard.BackColor = NeutralCardBackColor;
            lblSelectedProductName.Text = _allActiveProducts.Count == 0
                ? "Sistemde aktif ürün bulunmamaktadır."
                : "Filtreye uyan ürün bulunamadı.";
            lblCurrentStockValue.Text = "-";
            lblCurrentStockValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblMinStockValue.Text = "-";
            lblStockStatusBadge.Text = "İşlem yapmak için aktif bir ürün seçiniz.";
            lblStockStatusBadge.ForeColor = NeutralStatusColor;
            SetActionButtonsEnabled(false);
            return;
        }

        lblSelectedProductName.Text = $"{selected.Name} ({selected.Barcode})";
        lblCurrentStockValue.Text = selected.StockQuantity.ToString("N0", TurkishCulture);
        lblMinStockValue.Text = selected.MinStockLevel.ToString("N0", TurkishCulture);

        if (selected.StockQuantity <= selected.MinStockLevel)
        {
            pnlStockCard.BackColor = CriticalCardBackColor;
            lblCurrentStockValue.ForeColor = CriticalStatusColor;
            lblStockStatusBadge.Text = selected.StockQuantity == 0
                ? "KRİTİK UYARI: Stok tükendi!"
                : "KRİTİK STOK UYARISI: Stok kritik eşiğin altında veya eşit!";
            lblStockStatusBadge.ForeColor = CriticalStatusColor;
        }
        else
        {
            pnlStockCard.BackColor = NormalCardBackColor;
            lblCurrentStockValue.ForeColor = NormalStatusColor;
            lblStockStatusBadge.Text = "Stok seviyesi normal.";
            lblStockStatusBadge.ForeColor = NormalStatusColor;
        }

        SetActionButtonsEnabled(true);
    }

    private async Task LoadMovementsForSelectedProductAsync()
    {
        var currentVersion = Interlocked.Increment(ref _movementsLoadVersion);
        var selected = GetSelectedProduct();

        if (selected is null)
        {
            dgvMovements.DataSource = new List<StockMovement>();
            lblMovementsTitle.Text = "Son 50 Stok Hareketi";
            lblStatus.Text = "Görüntülenecek ürün seçilmedi.";
            return;
        }

        try
        {
            var movements = await _stockService.GetRecentMovementsAsync(selected.Id, RecentMovementsLimit);
            if (currentVersion != _movementsLoadVersion || IsDisposed)
            {
                return;
            }

            var list = movements.ToList();
            dgvMovements.DataSource = list;
            lblMovementsTitle.Text = $"Son {RecentMovementsLimit} Stok Hareketi — {selected.Name} ({list.Count} kayıt)";
            lblStatus.Text = $"Seçili ürün: {selected.Barcode} - {selected.Name} | Mevcut Stok: {selected.StockQuantity} | Kritik Eşik: {selected.MinStockLevel} | Hareket: {list.Count}";
        }
        catch (Exception ex)
        {
            if (currentVersion == _movementsLoadVersion && !IsDisposed)
            {
                MessageBox.Show(this, $"Stok hareket geçmişi yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void DgvMovements_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0)
        {
            return;
        }

        var columnName = dgvMovements.Columns[e.ColumnIndex].Name;

        if (columnName == colMovementType.Name && e.Value is StockMovementType movementType)
        {
            e.Value = movementType switch
            {
                StockMovementType.In => "Stok Girişi",
                StockMovementType.SaleOut => "Satış Çıkışı",
                StockMovementType.ReturnIn => "İade Girişi",
                StockMovementType.Adjustment => "Sayım Düzeltmesi",
                _ => movementType.ToString()
            };
            e.FormattingApplied = true;
            return;
        }

        if (columnName == colQuantityChange.Name && e.Value is int quantityChange)
        {
            e.Value = quantityChange > 0
                ? $"+{quantityChange}"
                : quantityChange.ToString(CultureInfo.InvariantCulture);

            if (e.CellStyle is not null)
            {
                e.CellStyle.ForeColor = quantityChange > 0
                    ? PositiveQuantityColor
                    : quantityChange < 0
                        ? NegativeQuantityColor
                        : dgvMovements.DefaultCellStyle.ForeColor;
                e.CellStyle.Font = _boldQuantityFont;
            }

            e.FormattingApplied = true;
            return;
        }

        if (columnName == colReferenceId.Name)
        {
            if (e.Value is int referenceId)
            {
                e.Value = $"#{referenceId}";
            }
            else
            {
                e.Value = "-";
            }

            e.FormattingApplied = true;
            return;
        }

        if (columnName == colNote.Name && (e.Value is null || e.Value == DBNull.Value || string.IsNullOrWhiteSpace(e.Value.ToString())))
        {
            e.Value = "-";
            e.FormattingApplied = true;
        }
    }

    private void DgvMovements_DataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        e.ThrowException = false;
    }

    private Product? GetSelectedProduct()
    {
        return (cmbProduct.SelectedItem as ProductSelectionItem)?.Product;
    }

    private void SetActionButtonsEnabled(bool enabled)
    {
        btnSaveStockIn.Enabled = enabled;
        btnSaveAdjustment.Enabled = enabled;
    }

    private static bool ContainsIgnoreCase(string source, string value)
    {
        return TurkishCulture.CompareInfo.IndexOf(source, value, CompareOptions.IgnoreCase) >= 0
            || source.Contains(value, StringComparison.OrdinalIgnoreCase);
    }

    private sealed class ProductSelectionItem
    {
        public ProductSelectionItem(Product product, string displayText)
        {
            Product = product;
            DisplayText = displayText;
        }

        public Product Product { get; }
        public int Id => Product.Id;
        public string DisplayText { get; }
    }
}
