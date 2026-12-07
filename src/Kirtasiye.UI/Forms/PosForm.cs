#nullable enable

using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using Kirtasiye.Core.DTOs;
using Kirtasiye.Core.Entities;
using Kirtasiye.Core.Enums;
using Kirtasiye.Core.Exceptions;
using Kirtasiye.Core.Interfaces;
using Kirtasiye.UI.Helpers;

namespace Kirtasiye.UI.Forms;

public partial class PosForm : Form
{
    private static readonly CultureInfo TurkishCulture = CultureInfo.GetCultureInfo("tr-TR");
    private static readonly Color OverStockBackColor = Color.FromArgb(254, 215, 170);
    private static readonly Color OverStockForeColor = Color.FromArgb(154, 52, 18);
    private static readonly Color OverStockSelectionBackColor = Color.FromArgb(234, 88, 12);
    private static readonly Color PositiveChangeColor = Color.FromArgb(21, 128, 61);
    private static readonly Color NegativeChangeColor = Color.FromArgb(220, 38, 38);

    private readonly IProductRepository _productRepository;
    private readonly ISaleService _saleService;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly BarcodeScannerHelper _barcodeScanner = new();
    private readonly BindingList<CartRowItem> _cartItems = new();

    private List<Product> _activeProducts = new();
    private string? _lastReceiptNo;
    private int? _editingPreviousQuantity;
    private bool _isReceivedAmountManuallyEdited;
    private bool _isUpdatingSummaryControls;
    private bool _isProgrammaticReceivedUpdate;
    private bool _isCompletingSale;
    private bool _gridEditErrorOccurred;
    private bool _pendingZeroQuantityPrompt;

    public PosForm(
        IProductRepository productRepository,
        ISaleService saleService,
        ICurrentUserContext currentUserContext)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        _saleService = saleService ?? throw new ArgumentNullException(nameof(saleService));
        _currentUserContext = currentUserContext ?? throw new ArgumentNullException(nameof(currentUserContext));

        InitializeComponent();

        dgvCart.DataSource = _cartItems;

        Load += PosForm_Load;
        FormClosed += PosForm_FormClosed;
        KeyPress += PosForm_KeyPress;

        _barcodeScanner.BarcodeScanned += OnBarcodeScanned;

        txtBarcode.KeyDown += TxtBarcode_KeyDown;
        txtQuickSearch.TextChanged += TxtQuickSearch_TextChanged;
        txtQuickSearch.KeyDown += QuickSearch_KeyDown;
        cmbQuickProducts.KeyDown += QuickSearch_KeyDown;

        btnAdd.Click += BtnAdd_Click;
        btnClearCart.Click += BtnClearCart_Click;
        btnCopyReceipt.Click += BtnCopyReceipt_Click;
        btnCompleteCash.Click += BtnCompleteCash_Click;
        btnCompleteCard.Click += BtnCompleteCard_Click;

        nudDiscount.ValueChanged += NudDiscount_ValueChanged;
        nudDiscount.KeyUp += NudDiscount_KeyUp;
        nudReceivedCash.ValueChanged += NudReceivedCash_ValueChanged;
        nudReceivedCash.TextChanged += NudReceivedCash_TextChanged;

        dgvCart.CellBeginEdit += DgvCart_CellBeginEdit;
        dgvCart.CellEndEdit += DgvCart_CellEndEdit;
        dgvCart.DataError += DgvCart_DataError;
        dgvCart.CellContentClick += DgvCart_CellContentClick;
        dgvCart.RowPrePaint += DgvCart_RowPrePaint;

        RecalculateSummary();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F2)
        {
            if (!_isCompletingSale)
            {
                _ = CompleteSaleAsync(PaymentType.Cash);
            }

            return true;
        }

        if (keyData == Keys.F3)
        {
            if (!_isCompletingSale)
            {
                _ = CompleteSaleAsync(PaymentType.Card);
            }

            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private async void PosForm_Load(object? sender, EventArgs e)
    {
        await LoadQuickProductsAsync();
        FocusBarcodeInput(selectAll: false);
    }

    private void PosForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _barcodeScanner.BarcodeScanned -= OnBarcodeScanned;
    }

    private void PosForm_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (_barcodeScanner.ProcessKeyPress(e.KeyChar, ActiveControl))
        {
            e.Handled = true;
        }
    }

    private void OnBarcodeScanned(string barcode)
    {
        if (IsDisposed || !IsHandleCreated)
        {
            return;
        }

        _ = InvokeAsync(async _ =>
        {
            if (!IsDisposed && IsHandleCreated)
            {
                await AddProductByBarcodeAsync(barcode);
            }
        });
    }

    private async void TxtBarcode_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
        {
            return;
        }

        e.SuppressKeyPress = true;
        e.Handled = true;
        _barcodeScanner.ResetBuffer();

        var barcode = txtBarcode.Text;
        await AddProductByBarcodeAsync(barcode);
    }

    private void TxtQuickSearch_TextChanged(object? sender, EventArgs e)
    {
        ApplyQuickSearchFilter();
    }

    private async void QuickSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
        {
            return;
        }

        e.SuppressKeyPress = true;
        e.Handled = true;
        await AddSelectedQuickProductAsync();
    }

    private async void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(txtBarcode.Text))
        {
            _barcodeScanner.ResetBuffer();
            await AddProductByBarcodeAsync(txtBarcode.Text);
            return;
        }

        if (cmbQuickProducts.SelectedItem is QuickProductItem { Product: not null })
        {
            await AddSelectedQuickProductAsync();
            return;
        }

        MessageBox.Show(
            this,
            "Lütfen bir barkod giriniz veya hızlı ürün listesinden ürün seçiniz.",
            "Bilgi",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        FocusBarcodeInput(selectAll: false);
    }

    private void BtnClearCart_Click(object? sender, EventArgs e)
    {
        if (_cartItems.Count == 0)
        {
            ResetCartAndSummary();
            FocusBarcodeInput(selectAll: false);
            return;
        }

        var confirm = MessageBox.Show(
            this,
            "Sepetteki tüm ürünleri temizlemek istediğinize emin misiniz?",
            "Sepeti Temizle",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        ResetCartAndSummary();
        lblStatus.Text = "Sepet temizlendi.";
        FocusBarcodeInput(selectAll: false);
    }

    private void BtnCopyReceipt_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_lastReceiptNo))
        {
            return;
        }

        try
        {
            Clipboard.SetText(_lastReceiptNo);
            lblStatus.Text = $"Fiş numarası panoya kopyalandı: {_lastReceiptNo}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                $"Fiş numarası panoya kopyalanamadı: {ex.Message}",
                "Uyarı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private async void BtnCompleteCash_Click(object? sender, EventArgs e)
    {
        await CompleteSaleAsync(PaymentType.Cash);
    }

    private async void BtnCompleteCard_Click(object? sender, EventArgs e)
    {
        await CompleteSaleAsync(PaymentType.Card);
    }

    private void NudDiscount_ValueChanged(object? sender, EventArgs e)
    {
        if (_isUpdatingSummaryControls)
        {
            return;
        }

        RecalculateSummary();
    }

    private void NudDiscount_KeyUp(object? sender, KeyEventArgs e)
    {
        if (_isUpdatingSummaryControls)
        {
            return;
        }

        if (TryParseDecimalInput(nudDiscount.Text, out var typedDiscount))
        {
            var subTotal = CalculateSubTotal();
            var clampedDiscount = Math.Clamp(typedDiscount, 0m, subTotal);
            var previewNetTotal = Math.Max(0m, subTotal - clampedDiscount);
            UpdateNetAndCashPreview(previewNetTotal);
        }
    }

    private void NudReceivedCash_ValueChanged(object? sender, EventArgs e)
    {
        if (_isProgrammaticReceivedUpdate || _isUpdatingSummaryControls)
        {
            return;
        }

        _isReceivedAmountManuallyEdited = true;
        UpdateChangeDisplay(nudReceivedCash.Value, GetCurrentNetTotal());
    }

    private void NudReceivedCash_TextChanged(object? sender, EventArgs e)
    {
        if (_isProgrammaticReceivedUpdate || _isUpdatingSummaryControls || !nudReceivedCash.ContainsFocus)
        {
            return;
        }

        if (TryParseDecimalInput(nudReceivedCash.Text, out var typedAmount) && typedAmount >= 0m)
        {
            _isReceivedAmountManuallyEdited = true;
            UpdateChangeDisplay(typedAmount, GetCurrentNetTotal());
        }
    }

    private void DgvCart_CellBeginEdit(object? sender, DataGridViewCellCancelEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= _cartItems.Count || e.ColumnIndex != colQuantity.Index)
        {
            return;
        }

        _editingPreviousQuantity = _cartItems[e.RowIndex].Quantity;
    }

    private void DgvCart_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= _cartItems.Count || e.ColumnIndex != colQuantity.Index)
        {
            _editingPreviousQuantity = null;
            return;
        }

        var item = _cartItems[e.RowIndex];
        var previousQty = _editingPreviousQuantity is > 0 ? _editingPreviousQuantity.Value : 1;
        _editingPreviousQuantity = null;

        if (item.Quantity <= 0)
        {
            item.Quantity = previousQty;
            dgvCart.InvalidateRow(e.RowIndex);
            RecalculateSummary();

            _pendingZeroQuantityPrompt = true;
            BeginInvoke(() => PromptRemoveZeroQuantityItem(item));
            return;
        }

        dgvCart.InvalidateRow(e.RowIndex);
        RecalculateSummary();
    }

    private void PromptRemoveZeroQuantityItem(CartRowItem item)
    {
        _pendingZeroQuantityPrompt = false;

        if (IsDisposed || !_cartItems.Contains(item))
        {
            return;
        }

        var confirm = MessageBox.Show(
            this,
            $"'{item.ProductName}' ürünü için 0 veya negatif adet girildi.\nBu satırı sepetten silmek ister misiniz?",
            "Satırı Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm == DialogResult.Yes)
        {
            _cartItems.Remove(item);
            lblStatus.Text = $"'{item.ProductName}' sepetten çıkarıldı.";
        }
        else
        {
            lblStatus.Text = $"'{item.ProductName}' için önceki geçerli adet ({item.Quantity}) korundu.";
        }

        dgvCart.Invalidate();
        RecalculateSummary();
    }

    private void DgvCart_DataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        e.ThrowException = false;
        e.Cancel = false;
        _gridEditErrorOccurred = true;

        dgvCart.CancelEdit();

        if (e.RowIndex >= 0 && e.RowIndex < _cartItems.Count && _editingPreviousQuantity is > 0)
        {
            _cartItems[e.RowIndex].Quantity = _editingPreviousQuantity.Value;
            dgvCart.InvalidateRow(e.RowIndex);
        }

        _editingPreviousQuantity = null;
        lblStatus.Text = "Geçersiz adet değeri girildi. Önceki geçerli adet geri yüklendi.";
        RecalculateSummary();
    }

    private void DgvCart_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= _cartItems.Count || e.ColumnIndex != colDelete.Index)
        {
            return;
        }

        if (dgvCart.IsCurrentCellInEditMode)
        {
            dgvCart.EndEdit();
        }

        if (e.RowIndex < _cartItems.Count)
        {
            var removedName = _cartItems[e.RowIndex].ProductName;
            _cartItems.RemoveAt(e.RowIndex);
            lblStatus.Text = $"'{removedName}' sepetten silindi.";
            RecalculateSummary();
        }
    }

    private void DgvCart_RowPrePaint(object? sender, DataGridViewRowPrePaintEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvCart.Rows.Count)
        {
            return;
        }

        var row = dgvCart.Rows[e.RowIndex];
        if (row.DataBoundItem is not CartRowItem item)
        {
            return;
        }

        if (item.Quantity > item.AvailableStock)
        {
            row.DefaultCellStyle.BackColor = OverStockBackColor;
            row.DefaultCellStyle.ForeColor = OverStockForeColor;
            row.DefaultCellStyle.SelectionBackColor = OverStockSelectionBackColor;
            row.DefaultCellStyle.SelectionForeColor = Color.White;
        }
        else
        {
            row.DefaultCellStyle.BackColor = dgvCart.DefaultCellStyle.BackColor;
            row.DefaultCellStyle.ForeColor = dgvCart.DefaultCellStyle.ForeColor;
            row.DefaultCellStyle.SelectionBackColor = dgvCart.DefaultCellStyle.SelectionBackColor;
            row.DefaultCellStyle.SelectionForeColor = dgvCart.DefaultCellStyle.SelectionForeColor;
        }
    }

    private async Task LoadQuickProductsAsync()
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

            _activeProducts = products
                .OrderBy(p => p.Name, StringComparer.Create(TurkishCulture, ignoreCase: true))
                .ToList();

            ApplyQuickSearchFilter();
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                lblStatus.Text = $"Hızlı ürün listesi yüklenemedi: {ex.Message}";
            }
        }
    }

    private void ApplyQuickSearchFilter()
    {
        var keyword = txtQuickSearch.Text.Trim();
        List<Product> filtered;

        if (string.IsNullOrWhiteSpace(keyword))
        {
            filtered = _activeProducts;
        }
        else
        {
            filtered = _activeProducts
                .Where(p =>
                    TurkishCulture.CompareInfo.IndexOf(p.Name, keyword, CompareOptions.IgnoreCase) >= 0 ||
                    p.Barcode.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        var items = new List<QuickProductItem>(filtered.Count + 1);

        if (string.IsNullOrWhiteSpace(keyword))
        {
            items.Add(new QuickProductItem(null, "— Hızlı ürün seçiniz —"));
        }
        else if (filtered.Count == 0)
        {
            items.Add(new QuickProductItem(null, "— Eşleşen aktif ürün bulunamadı —"));
        }

        foreach (var product in filtered)
        {
            var label = $"{product.Name} ({product.Barcode}) - {product.SalePrice.ToString("N2", TurkishCulture)} TL [Stok: {product.StockQuantity}]";
            items.Add(new QuickProductItem(product, label));
        }

        cmbQuickProducts.BeginUpdate();
        try
        {
            cmbQuickProducts.DisplayMember = nameof(QuickProductItem.DisplayText);
            cmbQuickProducts.DataSource = items;
            cmbQuickProducts.SelectedIndex = items.Count > 0 ? 0 : -1;
        }
        finally
        {
            cmbQuickProducts.EndUpdate();
        }

        lblQuickCount.Text = string.IsNullOrWhiteSpace(keyword)
            ? $"{filtered.Count} aktif ürün"
            : $"{filtered.Count} eşleşme";
    }

    private async Task AddSelectedQuickProductAsync()
    {
        if (cmbQuickProducts.SelectedItem is not QuickProductItem { Product: { } selectedProduct })
        {
            return;
        }

        var added = await AddProductByBarcodeAsync(selectedProduct.Barcode);
        if (added && !IsDisposed)
        {
            txtQuickSearch.Clear();
            ApplyQuickSearchFilter();
            FocusBarcodeInput(selectAll: false);
        }
    }

    private async Task<bool> AddProductByBarcodeAsync(string barcode)
    {
        if (_isCompletingSale || IsDisposed)
        {
            return false;
        }

        var normalizedBarcode = barcode?.Trim();
        if (string.IsNullOrWhiteSpace(normalizedBarcode))
        {
            return false;
        }

        try
        {
            var product = await _productRepository.GetByBarcodeAsync(normalizedBarcode, includeInactive: true);
            if (IsDisposed)
            {
                return false;
            }

            if (product is null)
            {
                MessageBox.Show(
                    this,
                    $"'{normalizedBarcode}' barkoduna sahip ürün bulunamadı.",
                    "Ürün Bulunamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                FocusBarcodeInput(selectAll: true);
                return false;
            }

            if (!product.IsActive)
            {
                MessageBox.Show(
                    this,
                    $"'{product.Name}' ({product.Barcode}) ürünü pasif durumda olduğu için sepete eklenemez.",
                    "Pasif Ürün",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                FocusBarcodeInput(selectAll: true);
                return false;
            }

            AddOrIncrementCartItem(product);
            txtBarcode.Clear();
            lblStatus.Text = $"'{product.Name}' sepete eklendi.";
            FocusBarcodeInput(selectAll: false);
            return true;
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                MessageBox.Show(
                    this,
                    $"Ürün eklenirken hata oluştu: {ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            return false;
        }
    }

    private void AddOrIncrementCartItem(Product product)
    {
        var existingIndex = -1;
        for (var i = 0; i < _cartItems.Count; i++)
        {
            if (_cartItems[i].ProductId == product.Id)
            {
                existingIndex = i;
                break;
            }
        }

        if (existingIndex >= 0)
        {
            var existing = _cartItems[existingIndex];
            existing.Barcode = product.Barcode;
            existing.ProductName = product.Name;
            existing.AvailableStock = product.StockQuantity;
            existing.UnitPrice = product.SalePrice;
            existing.Quantity += 1;

            SelectCartRow(existingIndex);
            dgvCart.InvalidateRow(existingIndex);
        }
        else
        {
            _cartItems.Add(new CartRowItem
            {
                ProductId = product.Id,
                Barcode = product.Barcode,
                ProductName = product.Name,
                AvailableStock = product.StockQuantity,
                UnitPrice = product.SalePrice,
                Quantity = 1
            });

            var newIndex = _cartItems.Count - 1;
            SelectCartRow(newIndex);
            dgvCart.InvalidateRow(newIndex);
        }

        RecalculateSummary();
    }

    private void SelectCartRow(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= dgvCart.Rows.Count)
        {
            return;
        }

        dgvCart.ClearSelection();
        dgvCart.Rows[rowIndex].Selected = true;
    }

    private async Task CompleteSaleAsync(PaymentType paymentType)
    {
        if (_isCompletingSale || IsDisposed)
        {
            return;
        }

        _gridEditErrorOccurred = false;
        if (dgvCart.IsCurrentCellInEditMode)
        {
            dgvCart.EndEdit();
        }

        if (_gridEditErrorOccurred || _pendingZeroQuantityPrompt)
        {
            return;
        }

        // Bekleyen NumericUpDown metin düzenlemelerini önce uygula (indirim önce, sonra alınan nakit)
        Validate();
        var discountAmount = nudDiscount.Value;
        var receivedCash = nudReceivedCash.Value;

        if (_cartItems.Count == 0)
        {
            MessageBox.Show(
                this,
                "Satış sepeti boş. Önce sepete ürün ekleyiniz.",
                "Sepet Boş",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            FocusBarcodeInput(selectAll: false);
            return;
        }

        var subTotal = CalculateSubTotal();
        var netTotal = Math.Max(0m, subTotal - discountAmount);

        var cartPayload = _cartItems
            .Select(item => new SaleCartItem(item.ProductId, item.Quantity))
            .ToList();

        var request = new SaleRequest(
            Items: cartPayload,
            PaymentType: paymentType,
            DiscountAmount: discountAmount,
            ReceivedAmount: paymentType == PaymentType.Cash ? receivedCash : netTotal,
            UserId: _currentUserContext.UserId);

        _isCompletingSale = true;
        SetControlsBusy(true);

        try
        {
            var result = await _saleService.CompleteSaleAsync(request);
            if (IsDisposed)
            {
                return;
            }

            _lastReceiptNo = result.ReceiptNo;
            lblLastReceipt.Text = $"Son Fiş: {result.ReceiptNo}";
            btnCopyReceipt.Enabled = true;

            ResetCartAndSummary();
            await LoadQuickProductsAsync();

            var paymentText = paymentType == PaymentType.Cash ? "Nakit" : "Kart";
            var successMessage = paymentType == PaymentType.Cash
                ? $"Satış başarıyla tamamlandı.\n\nFiş No: {result.ReceiptNo}\nÖdeme Türü: {paymentText}\nNet Tutar: {FormatCurrency(result.NetAmount)}\nPara Üstü: {FormatCurrency(result.ChangeAmount)}"
                : $"Satış başarıyla tamamlandı.\n\nFiş No: {result.ReceiptNo}\nÖdeme Türü: {paymentText}\nNet Tutar: {FormatCurrency(result.NetAmount)}";

            lblStatus.Text = $"Satış tamamlandı — Fiş No: {result.ReceiptNo} | Net Tutar: {FormatCurrency(result.NetAmount)}";

            MessageBox.Show(
                this,
                successMessage,
                "Satış Tamamlandı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            FocusBarcodeInput(selectAll: false);
        }
        catch (InsufficientStockException ex)
        {
            if (IsDisposed)
            {
                return;
            }

            MessageBox.Show(
                this,
                ex.Message,
                "Yetersiz Stok",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            await RefreshCartStockSnapshotAsync();
        }
        catch (BusinessException ex)
        {
            if (IsDisposed)
            {
                return;
            }

            MessageBox.Show(
                this,
                ex.Message,
                "Satış Tamamlanamadı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            if (IsDisposed)
            {
                return;
            }

            MessageBox.Show(
                this,
                $"Satış tamamlanırken hata oluştu: {ex.Message}",
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            _isCompletingSale = false;
            if (!IsDisposed)
            {
                SetControlsBusy(false);
            }
        }
    }

    private async Task RefreshCartStockSnapshotAsync()
    {
        await LoadQuickProductsAsync();
        if (IsDisposed)
        {
            return;
        }

        var stockMap = _activeProducts.ToDictionary(p => p.Id, p => p.StockQuantity);
        foreach (var item in _cartItems)
        {
            if (stockMap.TryGetValue(item.ProductId, out var latestStock))
            {
                item.AvailableStock = latestStock;
            }
        }

        dgvCart.Invalidate();
        UpdateStockWarningBanner();
    }

    private void ResetCartAndSummary()
    {
        _cartItems.Clear();
        _isReceivedAmountManuallyEdited = false;

        _isUpdatingSummaryControls = true;
        try
        {
            nudDiscount.Value = 0m;
            nudDiscount.Maximum = 0m;
        }
        finally
        {
            _isUpdatingSummaryControls = false;
        }

        SetReceivedCashProgrammatically(0m);
        RecalculateSummary();
    }

    private void RecalculateSummary()
    {
        var subTotal = CalculateSubTotal();

        _isUpdatingSummaryControls = true;
        try
        {
            var maxDiscount = Math.Max(0m, subTotal);
            if (nudDiscount.Value > maxDiscount)
            {
                nudDiscount.Value = maxDiscount;
            }

            nudDiscount.Maximum = maxDiscount;
        }
        finally
        {
            _isUpdatingSummaryControls = false;
        }

        if (_cartItems.Count == 0)
        {
            _isReceivedAmountManuallyEdited = false;
        }

        var netTotal = Math.Max(0m, subTotal - nudDiscount.Value);

        lblSubTotalValue.Text = FormatCurrency(subTotal);
        lblNetTotalValue.Text = FormatCurrency(netTotal);

        if (!_isReceivedAmountManuallyEdited)
        {
            SetReceivedCashProgrammatically(netTotal);
        }

        UpdateChangeDisplay(nudReceivedCash.Value, netTotal);
        UpdateStockWarningBanner();
    }

    private void UpdateNetAndCashPreview(decimal previewNetTotal)
    {
        lblNetTotalValue.Text = FormatCurrency(previewNetTotal);

        if (!_isReceivedAmountManuallyEdited)
        {
            SetReceivedCashProgrammatically(previewNetTotal);
        }

        var currentReceived = TryParseDecimalInput(nudReceivedCash.Text, out var parsed)
            ? parsed
            : nudReceivedCash.Value;

        UpdateChangeDisplay(currentReceived, previewNetTotal);
    }

    private void SetReceivedCashProgrammatically(decimal amount)
    {
        _isProgrammaticReceivedUpdate = true;
        try
        {
            var safeAmount = Math.Max(0m, amount);
            if (safeAmount > nudReceivedCash.Maximum)
            {
                nudReceivedCash.Maximum = safeAmount;
            }

            nudReceivedCash.Value = safeAmount;
        }
        finally
        {
            _isProgrammaticReceivedUpdate = false;
        }
    }

    private void UpdateChangeDisplay(decimal receivedAmount, decimal netTotal)
    {
        var change = receivedAmount - netTotal;
        lblChangeValue.Text = FormatCurrency(change);
        lblChangeValue.ForeColor = change < 0m ? NegativeChangeColor : PositiveChangeColor;
    }

    private void UpdateStockWarningBanner()
    {
        var hasOverStock = _cartItems.Any(i => i.Quantity > i.AvailableStock);
        lblStockWarning.Visible = hasOverStock;
    }

    private decimal CalculateSubTotal()
    {
        decimal total = 0m;
        foreach (var item in _cartItems)
        {
            total += item.LineTotal;
        }

        return total;
    }

    private decimal GetCurrentNetTotal()
    {
        var subTotal = CalculateSubTotal();
        var discount = TryParseDecimalInput(nudDiscount.Text, out var typedDiscount)
            ? Math.Clamp(typedDiscount, 0m, subTotal)
            : nudDiscount.Value;

        return Math.Max(0m, subTotal - discount);
    }

    private void SetControlsBusy(bool busy)
    {
        btnCompleteCash.Enabled = !busy;
        btnCompleteCard.Enabled = !busy;
        btnClearCart.Enabled = !busy;
        btnAdd.Enabled = !busy;
        dgvCart.Enabled = !busy;
        nudDiscount.Enabled = !busy;
        nudReceivedCash.Enabled = !busy;
    }

    private void FocusBarcodeInput(bool selectAll)
    {
        if (IsDisposed || !txtBarcode.CanFocus)
        {
            return;
        }

        txtBarcode.Focus();
        if (selectAll)
        {
            txtBarcode.SelectAll();
        }
    }

    private static bool TryParseDecimalInput(string? text, out decimal value)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            value = 0m;
            return false;
        }

        return decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value) ||
               decimal.TryParse(text, NumberStyles.Number, TurkishCulture, out value);
    }

    private static string FormatCurrency(decimal amount)
    {
        return $"{amount.ToString("N2", TurkishCulture)} TL";
    }

    private sealed record QuickProductItem(Product? Product, string DisplayText);

    private sealed class CartRowItem : INotifyPropertyChanged
    {
        private string _barcode = string.Empty;
        private string _productName = string.Empty;
        private int _availableStock;
        private decimal _unitPrice;
        private int _quantity;

        public event PropertyChangedEventHandler? PropertyChanged;

        public int ProductId { get; init; }

        public string Barcode
        {
            get => _barcode;
            set
            {
                if (_barcode == value)
                {
                    return;
                }

                _barcode = value;
                OnPropertyChanged();
            }
        }

        public string ProductName
        {
            get => _productName;
            set
            {
                if (_productName == value)
                {
                    return;
                }

                _productName = value;
                OnPropertyChanged();
            }
        }

        public int AvailableStock
        {
            get => _availableStock;
            set
            {
                if (_availableStock == value)
                {
                    return;
                }

                _availableStock = value;
                OnPropertyChanged();
            }
        }

        public decimal UnitPrice
        {
            get => _unitPrice;
            set
            {
                if (_unitPrice == value)
                {
                    return;
                }

                _unitPrice = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LineTotal));
            }
        }

        public int Quantity
        {
            get => _quantity;
            set
            {
                if (_quantity == value)
                {
                    return;
                }

                _quantity = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LineTotal));
            }
        }

        public decimal LineTotal => Math.Round(UnitPrice * Quantity, 2, MidpointRounding.AwayFromZero);

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
