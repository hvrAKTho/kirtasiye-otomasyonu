using System.Globalization;
using Kirtasiye.Core.Entities;
using Kirtasiye.Core.Exceptions;
using Kirtasiye.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Kirtasiye.UI.Forms;

public partial class ProductEditForm : Form
{
    private static readonly CultureInfo TurkishCulture = CultureInfo.GetCultureInfo("tr-TR");

    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IStockAlertService _stockAlertService;
    private readonly IServiceProvider _serviceProvider;
    private readonly Font _marginRegularFont;
    private readonly Font _marginBoldFont;
    private Product? _editingProduct;
    private bool _activateOnSave;

    public ProductEditForm(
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

        _marginRegularFont = new Font(lblMarginInfo.Font, FontStyle.Regular);
        _marginBoldFont = new Font(lblMarginInfo.Font, FontStyle.Bold);

        Load += ProductEditForm_Load;
        FormClosed += ProductEditForm_FormClosed;
        nudPurchasePrice.ValueChanged += PriceValueChanged;
        nudSalePrice.ValueChanged += PriceValueChanged;
        btnAddCategory.Click += BtnAddCategory_Click;
        btnSave.Click += BtnSave_Click;

        UpdateMarginInfo();
    }

    public void ConfigureForNew()
    {
        _editingProduct = null;
        _activateOnSave = false;
        Text = "Yeni Ürün Ekle";
        lblInitialStock.Text = "Açılış Stoğu:";
        nudInitialStock.Enabled = true;
        nudInitialStock.ReadOnly = false;
        nudInitialStock.Value = 0m;
        lblStockInfo.Text = "Açılış stoğu 0'dan büyük girilirse otomatik ilk stok girişi hareketi oluşturulur.";
    }

    public void ConfigureForEdit(Product product, bool activateOnSave = false)
    {
        ArgumentNullException.ThrowIfNull(product);

        _editingProduct = product;
        _activateOnSave = activateOnSave;
        Text = activateOnSave ? "Ürünü Düzenle ve Aktifleştir" : "Ürün Düzenle";
        lblInitialStock.Text = "Mevcut Stok:";
        nudInitialStock.Enabled = false;
        nudInitialStock.ReadOnly = true;
        nudInitialStock.Value = Math.Clamp(product.StockQuantity, nudInitialStock.Minimum, nudInitialStock.Maximum);
        lblStockInfo.Text = "Stok değişimi Stok Girişi ekranından yapılır.";
    }

    private void ProductEditForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _marginRegularFont.Dispose();
        _marginBoldFont.Dispose();
    }

    private void PriceValueChanged(object? sender, EventArgs e)
    {
        UpdateMarginInfo();
    }

    private void UpdateMarginInfo()
    {
        var purchasePrice = nudPurchasePrice.Value;
        var salePrice = nudSalePrice.Value;
        var diff = salePrice - purchasePrice;

        if (salePrice > purchasePrice)
        {
            lblMarginInfo.Font = _marginRegularFont;
            lblMarginInfo.ForeColor = Color.FromArgb(21, 128, 61);
            lblMarginInfo.Text = $"Birim Kâr: +{diff.ToString("N2", TurkishCulture)} TL";
        }
        else if (salePrice == purchasePrice)
        {
            lblMarginInfo.Font = _marginRegularFont;
            lblMarginInfo.ForeColor = Color.FromArgb(217, 119, 6);
            lblMarginInfo.Text = "Uyarı: Alış ve satış fiyatı eşit (Kâr: 0,00 TL)";
        }
        else
        {
            lblMarginInfo.Font = _marginBoldFont;
            lblMarginInfo.ForeColor = Color.FromArgb(220, 38, 38);
            lblMarginInfo.Text = $"DİKKAT: Satış fiyatı alış fiyatından düşük! ({diff.ToString("N2", TurkishCulture)} TL zarar)";
        }
    }

    private async void ProductEditForm_Load(object? sender, EventArgs e)
    {
        try
        {
            await LoadCategoriesAsync(_editingProduct?.CategoryId);

            if (_editingProduct is not null)
            {
                txtBarcode.Text = _editingProduct.Barcode;
                txtName.Text = _editingProduct.Name;
                nudPurchasePrice.Value = Math.Clamp(_editingProduct.PurchasePrice, nudPurchasePrice.Minimum, nudPurchasePrice.Maximum);
                nudSalePrice.Value = Math.Clamp(_editingProduct.SalePrice, nudSalePrice.Minimum, nudSalePrice.Maximum);
                nudMinStockLevel.Value = Math.Clamp(_editingProduct.MinStockLevel, nudMinStockLevel.Minimum, nudMinStockLevel.Maximum);
                nudInitialStock.Value = Math.Clamp(_editingProduct.StockQuantity, nudInitialStock.Minimum, nudInitialStock.Maximum);
            }
            else
            {
                nudPurchasePrice.Value = 0m;
                nudSalePrice.Value = 1.00m;
                nudMinStockLevel.Value = 5m;
                nudInitialStock.Value = 0m;
            }

            UpdateMarginInfo();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Form verileri yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            btnSave.Enabled = false;
        }
    }

    private async Task LoadCategoriesAsync(int? preferredCategoryId = null)
    {
        var categories = (await _categoryRepository.GetAllAsync(includeInactive: false)).ToList();

        cmbCategory.DisplayMember = nameof(Category.Name);
        cmbCategory.ValueMember = nameof(Category.Id);

        if (categories.Count == 0)
        {
            cmbCategory.DataSource = null;
            btnSave.Enabled = false;
            MessageBox.Show(
                this,
                "Ürün kaydedebilmek için en az bir aktif kategori bulunmalıdır. '+' butonu ile yeni kategori ekleyebilirsiniz.",
                "Aktif Kategori Bulunamadı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        cmbCategory.DataSource = categories;
        btnSave.Enabled = true;

        if (preferredCategoryId.HasValue && categories.Any(c => c.Id == preferredCategoryId.Value))
        {
            cmbCategory.SelectedValue = preferredCategoryId.Value;
        }
        else if (_editingProduct is not null && preferredCategoryId == _editingProduct.CategoryId)
        {
            // Ürünün önceki kategorisi pasifse kullanıcıyı aktif bir kategori seçmeye yönlendir.
            cmbCategory.SelectedIndex = -1;
        }
        else
        {
            cmbCategory.SelectedIndex = 0;
        }
    }

    private async void BtnAddCategory_Click(object? sender, EventArgs e)
    {
        try
        {
            var previousSelectedId = cmbCategory.SelectedValue is int currentId ? currentId : (int?)null;
            var previousIds = (await _categoryRepository.GetAllAsync(includeInactive: false))
                .Select(c => c.Id)
                .ToHashSet();

            using var categoryForm = _serviceProvider.GetRequiredService<CategoryForm>();
            categoryForm.ShowDialog(this);

            var updatedCategories = await _categoryRepository.GetAllAsync(includeInactive: false);
            var newlyAdded = updatedCategories.FirstOrDefault(c => !previousIds.Contains(c.Id));
            var targetId = newlyAdded?.Id ?? previousSelectedId;

            await LoadCategoriesAsync(targetId);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Kategoriler güncellenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BtnSave_Click(object? sender, EventArgs e)
    {
        var barcode = txtBarcode.Text.Trim();
        var name = txtName.Text.Trim();

        if (string.IsNullOrWhiteSpace(barcode))
        {
            MessageBox.Show(this, "Barkod alanı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtBarcode.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show(this, "Ürün adı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtName.Focus();
            return;
        }

        if (cmbCategory.SelectedValue is not int categoryId || categoryId <= 0)
        {
            MessageBox.Show(this, "Lütfen geçerli bir aktif kategori seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            cmbCategory.Focus();
            return;
        }

        var purchasePrice = nudPurchasePrice.Value;
        var salePrice = nudSalePrice.Value;
        var minStockLevel = Convert.ToInt32(nudMinStockLevel.Value);
        var initialStock = Convert.ToInt32(nudInitialStock.Value);

        if (purchasePrice < 0m)
        {
            MessageBox.Show(this, "Alış fiyatı negatif olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            nudPurchasePrice.Focus();
            return;
        }

        if (salePrice <= 0m)
        {
            MessageBox.Show(this, "Satış fiyatı 0'dan büyük olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            nudSalePrice.Focus();
            return;
        }

        if (purchasePrice > salePrice)
        {
            var lossConfirm = MessageBox.Show(
                this,
                $"Alış fiyatı ({purchasePrice.ToString("N2", TurkishCulture)} TL), satış fiyatından ({salePrice.ToString("N2", TurkishCulture)} TL) yüksek! Zararına satış fiyatıyla kaydetmek istediğinize emin misiniz?",
                "Zararına Fiyat Uyarısı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (lossConfirm != DialogResult.Yes)
            {
                nudSalePrice.Focus();
                return;
            }
        }
        else if (purchasePrice == salePrice)
        {
            var zeroMarginConfirm = MessageBox.Show(
                this,
                $"Alış fiyatı ile satış fiyatı birbirine eşit ({salePrice.ToString("N2", TurkishCulture)} TL - %0 kâr). Bu şekilde kaydetmek istediğinize emin misiniz?",
                "Kârsız Satış Uyarısı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (zeroMarginConfirm != DialogResult.Yes)
            {
                nudSalePrice.Focus();
                return;
            }
        }

        btnSave.Enabled = false;
        try
        {
            var existingByBarcode = await _productRepository.GetByBarcodeAsync(barcode, includeInactive: true);
            if (existingByBarcode is not null && existingByBarcode.Id != _editingProduct?.Id)
            {
                if (existingByBarcode.IsActive)
                {
                    MessageBox.Show(
                        this,
                        $"Bu barkod ('{barcode}') zaten aktif '{existingByBarcode.Name}' ürününde kullanılıyor.",
                        "Mükerrer Barkod",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtBarcode.Focus();
                    txtBarcode.SelectAll();
                    return;
                }

                var reactivateByBarcode = MessageBox.Show(
                    this,
                    $"Bu barkoda sahip silinmiş (pasif) bir ürün bulundu: '{existingByBarcode.Name}' (Mevcut Stok: {existingByBarcode.StockQuantity}).\n\nGirdiğiniz güncel ürün/fiyat bilgileriyle bu ürünü yeniden aktif hale getirmek ister misiniz?",
                    "Pasif Ürün Bulundu",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (reactivateByBarcode != DialogResult.Yes)
                {
                    txtBarcode.Focus();
                    txtBarcode.SelectAll();
                    return;
                }

                await ReactivateWithDetailsAsync(
                    existingByBarcode.Id,
                    barcode,
                    name,
                    categoryId,
                    purchasePrice,
                    salePrice,
                    minStockLevel);
                return;
            }

            var sameNameMatches = await _productRepository.FindByNameAsync(
                name,
                includeInactive: true,
                excludeId: _editingProduct?.Id);

            if (_editingProduct is null)
            {
                var inactiveNameMatch = sameNameMatches.FirstOrDefault(p => !p.IsActive);
                if (inactiveNameMatch is not null)
                {
                    var nameReactivateChoice = MessageBox.Show(
                        this,
                        $"'{inactiveNameMatch.Name}' adında silinmiş (pasif) bir ürün bulundu (Eski Barkod: {inactiveNameMatch.Barcode}, Stok: {inactiveNameMatch.StockQuantity}).\n\n[Evet]: Eski pasif ürünü yeni girdiğiniz barkod ve fiyatlarla yeniden aktifleştir\n[Hayır]: Yeni barkodla ayrı bir ürün olarak ekle\n[İptal]: Vazgeç",
                        "Benzer Pasif Ürün Bulundu",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Question);

                    if (nameReactivateChoice == DialogResult.Cancel)
                    {
                        return;
                    }

                    if (nameReactivateChoice == DialogResult.Yes)
                    {
                        await ReactivateWithDetailsAsync(
                            inactiveNameMatch.Id,
                            barcode,
                            name,
                            categoryId,
                            purchasePrice,
                            salePrice,
                            minStockLevel);
                        return;
                    }
                }
            }

            var activeNameMatch = sameNameMatches.FirstOrDefault(p => p.IsActive);
            if (activeNameMatch is not null)
            {
                var duplicateNameConfirm = MessageBox.Show(
                    this,
                    $"Aynı isimde aktif bir ürün mevcut (Barkod: {activeNameMatch.Barcode}). Farklı barkodla ikinci bir ürün olarak kaydetmek istiyor musunuz?",
                    "Aynı İsimde Aktif Ürün",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (duplicateNameConfirm != DialogResult.Yes)
                {
                    txtName.Focus();
                    txtName.SelectAll();
                    return;
                }
            }

            if (_editingProduct is null)
            {
                await _productRepository.AddAsync(new Product
                {
                    Barcode = barcode,
                    Name = name,
                    CategoryId = categoryId,
                    PurchasePrice = purchasePrice,
                    SalePrice = salePrice,
                    StockQuantity = initialStock,
                    MinStockLevel = minStockLevel,
                    IsActive = true
                });

                _stockAlertService.NotifyStockChanged();
            }
            else
            {
                await _productRepository.UpdateAsync(new Product
                {
                    Id = _editingProduct.Id,
                    Barcode = barcode,
                    Name = name,
                    CategoryId = categoryId,
                    PurchasePrice = purchasePrice,
                    SalePrice = salePrice,
                    MinStockLevel = minStockLevel
                });

                if (_activateOnSave)
                {
                    await _productRepository.ActivateProductAsync(_editingProduct.Id, activateParentCategory: false);
                    _stockAlertService.NotifyStockChanged();
                }
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(this, ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Ürün kaydedilirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed)
            {
                btnSave.Enabled = true;
            }
        }
    }

    private async Task ReactivateWithDetailsAsync(
        int productId,
        string barcode,
        string name,
        int categoryId,
        decimal purchasePrice,
        decimal salePrice,
        int minStockLevel)
    {
        await _productRepository.UpdateAsync(new Product
        {
            Id = productId,
            Barcode = barcode,
            Name = name,
            CategoryId = categoryId,
            PurchasePrice = purchasePrice,
            SalePrice = salePrice,
            MinStockLevel = minStockLevel
        });

        await _productRepository.ActivateProductAsync(productId, activateParentCategory: false);
        _stockAlertService.NotifyStockChanged();

        DialogResult = DialogResult.OK;
        Close();
    }
}
