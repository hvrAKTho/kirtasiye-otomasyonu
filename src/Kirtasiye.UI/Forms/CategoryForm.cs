using Kirtasiye.Core.Entities;
using Kirtasiye.Core.Exceptions;
using Kirtasiye.Core.Interfaces;

namespace Kirtasiye.UI.Forms;

public partial class CategoryForm : Form
{
    private static readonly Color SoftDeleteButtonColor = Color.FromArgb(220, 38, 38);
    private static readonly Color PermanentDeleteButtonColor = Color.FromArgb(153, 27, 27);

    private readonly ICategoryRepository _categoryRepository;
    private readonly IStockAlertService _stockAlertService;
    private readonly Font _italicRowFont;
    private bool _isLoading;
    private bool _isBusy;

    public CategoryForm(ICategoryRepository categoryRepository, IStockAlertService stockAlertService)
    {
        _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
        _stockAlertService = stockAlertService ?? throw new ArgumentNullException(nameof(stockAlertService));

        InitializeComponent();

        _italicRowFont = new Font(dgvCategories.Font, FontStyle.Italic);

        Load += CategoryForm_Load;
        FormClosed += CategoryForm_FormClosed;
        chkShowInactive.CheckedChanged += ChkShowInactive_CheckedChanged;
        dgvCategories.SelectionChanged += DgvCategories_SelectionChanged;
        dgvCategories.CellFormatting += DgvCategories_CellFormatting;
        dgvCategories.RowPrePaint += DgvCategories_RowPrePaint;
        btnAdd.Click += BtnAdd_Click;
        btnRename.Click += BtnRename_Click;
        btnDeactivate.Click += BtnDeactivate_Click;
        btnActivate.Click += BtnActivate_Click;
    }

    private async void CategoryForm_Load(object? sender, EventArgs e)
    {
        await LoadCategoriesAsync();
    }

    private void CategoryForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _italicRowFont.Dispose();
    }

    private async void ChkShowInactive_CheckedChanged(object? sender, EventArgs e)
    {
        await LoadCategoriesAsync();
    }

    private void DgvCategories_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isLoading)
        {
            return;
        }

        if (GetSelectedCategory() is { } selected)
        {
            txtCategoryName.Text = selected.Name;
        }

        UpdateActionButtons();
    }

    private void DgvCategories_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        var columnName = dgvCategories.Columns[e.ColumnIndex].Name;
        if (columnName == colIsActive.Name && e.Value is bool isActive)
        {
            e.Value = isActive ? "Aktif" : "Pasif";
            e.FormattingApplied = true;
        }
        else if (columnName == colTotalStock.Name && e.Value is int totalStock)
        {
            e.Value = $"{totalStock} adet";
            e.FormattingApplied = true;
        }
    }

    private void DgvCategories_RowPrePaint(object? sender, DataGridViewRowPrePaintEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvCategories.Rows.Count)
        {
            return;
        }

        var row = dgvCategories.Rows[e.RowIndex];
        if (row.DataBoundItem is Category cat && !cat.IsActive)
        {
            row.DefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            row.DefaultCellStyle.ForeColor = Color.FromArgb(100, 116, 139);
            row.DefaultCellStyle.Font = _italicRowFont;
        }
        else
        {
            row.DefaultCellStyle.BackColor = dgvCategories.DefaultCellStyle.BackColor;
            row.DefaultCellStyle.ForeColor = dgvCategories.DefaultCellStyle.ForeColor;
            row.DefaultCellStyle.Font = dgvCategories.DefaultCellStyle.Font;
        }
    }

    private async void BtnAdd_Click(object? sender, EventArgs e)
    {
        var name = txtCategoryName.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show(this, "Lütfen kategori adını giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtCategoryName.Focus();
            return;
        }

        try
        {
            SetBusyState(true);

            var existing = await _categoryRepository.GetByNameAsync(name, includeInactive: true);
            if (existing is not null)
            {
                if (existing.IsActive)
                {
                    MessageBox.Show(
                        this,
                        "Bu isimde aktif bir kategori zaten mevcut.",
                        "Mükerrer Kategori",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtCategoryName.Focus();
                    return;
                }

                var reactivateConfirm = MessageBox.Show(
                    this,
                    $"'{existing.Name}' kategorisi daha önce silinmiş (pasife alınmış). Yeniden aktif hale getirilsin mi?",
                    "Pasif Kategori Bulundu",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (reactivateConfirm != DialogResult.Yes)
                {
                    txtCategoryName.Focus();
                    return;
                }

                if (await ReactivateCategoryFlowAsync(existing))
                {
                    txtCategoryName.Clear();
                    await LoadCategoriesAsync(selectCategoryId: existing.Id);
                }

                return;
            }

            var id = await _categoryRepository.AddAsync(new Category
            {
                Name = name,
                IsActive = true
            });

            txtCategoryName.Clear();
            await LoadCategoriesAsync(selectCategoryId: id);
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(this, ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Kategori eklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private async void BtnRename_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedCategory();
        if (selected is null)
        {
            MessageBox.Show(this, "Lütfen yeniden adlandırılacak kategoriyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var newName = txtCategoryName.Text.Trim();
        if (string.IsNullOrWhiteSpace(newName))
        {
            MessageBox.Show(this, "Yeni kategori adı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtCategoryName.Focus();
            return;
        }

        try
        {
            SetBusyState(true);

            var existing = await _categoryRepository.GetByNameAsync(newName, includeInactive: true);
            if (existing is not null && existing.Id != selected.Id)
            {
                var statusText = existing.IsActive ? "aktif" : "pasif";
                MessageBox.Show(
                    this,
                    $"'{existing.Name}' adında başka bir {statusText} kategori zaten mevcut.",
                    "Mükerrer Kategori",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtCategoryName.Focus();
                return;
            }

            await _categoryRepository.UpdateAsync(new Category
            {
                Id = selected.Id,
                Name = newName,
                IsActive = selected.IsActive
            });

            await LoadCategoriesAsync(selectCategoryId: selected.Id);
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(this, ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Kategori güncellenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private async void BtnDeactivate_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedCategory();
        if (selected is null)
        {
            MessageBox.Show(this, "Lütfen işlem yapılacak kategoriyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            SetBusyState(true);

            var usage = await _categoryRepository.GetCategoryUsageAsync(selected.Id);

            if (selected.IsActive)
            {
                if (usage.ActiveProducts > 0)
                {
                    var cascadeConfirm = MessageBox.Show(
                        this,
                        $"'{selected.Name}' kategorisine bağlı {usage.ActiveProducts} adet AKTİF ürün bulunuyor.\n\nKategoriyi pasife alırsanız bağlı {usage.ActiveProducts} ürün de otomatik olarak pasife alınacaktır. Onaylıyor musunuz?",
                        "Bağlı Aktif Ürünler Mevcut",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2);

                    if (cascadeConfirm != DialogResult.Yes)
                    {
                        return;
                    }

                    await _categoryRepository.DeactivateWithProductsAsync(selected.Id);
                    _stockAlertService.NotifyStockChanged();
                }
                else
                {
                    var softConfirm = MessageBox.Show(
                        this,
                        $"'{selected.Name}' kategorisini pasife almak istediğinize emin misiniz?",
                        "Kategori Pasife Alma Onayı",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (softConfirm != DialogResult.Yes)
                    {
                        return;
                    }

                    await _categoryRepository.DeactivateAsync(selected.Id);
                }

                txtCategoryName.Clear();
                await LoadCategoriesAsync();
                return;
            }

            // Seçili kategori zaten pasif: Kalıcı Silme (Hard-Delete) akışı
            if (usage.SoldProducts > 0)
            {
                MessageBox.Show(
                    this,
                    $"'{selected.Name}' kategorisine bağlı {usage.SoldProducts} adet üründe geçmiş satış fişi kayıtları bulunduğu için bu kategori kalıcı olarak silinemez.\n\nKategoriyi kaldırmak istiyorsanız önce ilgili ürünleri düzenleyerek başka bir aktif kategoriye taşıyabilirsiniz.",
                    "Kalıcı Silme Engellendi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (usage.PassiveProducts > 0)
            {
                var permanentWithProductsConfirm = MessageBox.Show(
                    this,
                    $"'{selected.Name}' kategorisi ve içindeki hiç satılmamış {usage.PassiveProducts} adet pasif ürün veritabanından KALICI OLARAK silinecektir. Bu işlem geri alınamaz! Onaylıyor musunuz?",
                    "Kalıcı Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (permanentWithProductsConfirm != DialogResult.Yes)
                {
                    return;
                }

                await _categoryRepository.DeletePermanentAsync(selected.Id, deleteUnsoldPassiveProducts: true);
                _stockAlertService.NotifyStockChanged();
            }
            else
            {
                var permanentConfirm = MessageBox.Show(
                    this,
                    $"'{selected.Name}' kategorisi KALICI OLARAK silinsin mi? Bu işlem geri alınamaz!",
                    "Kalıcı Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (permanentConfirm != DialogResult.Yes)
                {
                    return;
                }

                await _categoryRepository.DeletePermanentAsync(selected.Id, deleteUnsoldPassiveProducts: false);
            }

            txtCategoryName.Clear();
            await LoadCategoriesAsync();
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(this, ex.Message, "İşlem Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Kategori silme işlemi sırasında hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private async void BtnActivate_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedCategory();
        if (selected is null)
        {
            MessageBox.Show(this, "Lütfen aktifleştirilecek kategoriyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (selected.IsActive)
        {
            MessageBox.Show(this, "Seçili kategori zaten aktif durumda.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            SetBusyState(true);
            if (await ReactivateCategoryFlowAsync(selected))
            {
                await LoadCategoriesAsync(selectCategoryId: selected.Id);
            }
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(this, ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Kategori aktifleştirilirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private async Task<bool> ReactivateCategoryFlowAsync(Category category)
    {
        var usage = await _categoryRepository.GetCategoryUsageAsync(category.Id);
        var activateProducts = false;

        if (usage.PassiveProducts > 0)
        {
            var choice = MessageBox.Show(
                this,
                $"'{category.Name}' kategorisine bağlı {usage.PassiveProducts} adet pasif ürün bulunuyor.\n\n[Evet]: Kategoriyle birlikte bağlı {usage.PassiveProducts} pasif ürünü de aktifleştir\n[Hayır]: Yalnızca kategoriyi aktifleştir (ürünler pasif kalsın)\n[İptal]: Vazgeç",
                "Bağlı Pasif Ürünler Bulundu",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (choice == DialogResult.Cancel)
            {
                return false;
            }

            activateProducts = choice == DialogResult.Yes;
        }

        await _categoryRepository.ActivateCategoryAsync(category.Id, activateProducts);
        _stockAlertService.NotifyStockChanged();
        return true;
    }

    private async Task LoadCategoriesAsync(int? selectCategoryId = null)
    {
        try
        {
            _isLoading = true;
            var items = (await _categoryRepository.GetAllAsync(includeInactive: chkShowInactive.Checked)).ToList();
            dgvCategories.DataSource = items;

            var activeCategories = items.Where(c => c.IsActive).ToList();
            var totalActiveVariety = activeCategories.Sum(c => c.ActiveProductCount);
            lblSummary.Text = $"Toplam {activeCategories.Count} aktif kategori | {totalActiveVariety} çeşit aktif ürün";

            if (selectCategoryId.HasValue)
            {
                foreach (DataGridViewRow row in dgvCategories.Rows)
                {
                    if (row.DataBoundItem is Category cat && cat.Id == selectCategoryId.Value)
                    {
                        row.Selected = true;
                        dgvCategories.CurrentCell = row.Cells[0];
                        break;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Kategoriler yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _isLoading = false;
            if (GetSelectedCategory() is { } selected)
            {
                txtCategoryName.Text = selected.Name;
            }
            UpdateActionButtons();
        }
    }

    private Category? GetSelectedCategory()
    {
        return dgvCategories.CurrentRow?.DataBoundItem as Category;
    }

    private void SetBusyState(bool isBusy)
    {
        _isBusy = isBusy;
        btnAdd.Enabled = !isBusy;
        btnRename.Enabled = !isBusy;
        UpdateActionButtons();
    }

    private void UpdateActionButtons()
    {
        var selected = GetSelectedCategory();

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
            btnDeactivate.Enabled = !_isBusy;
            btnDeactivate.Text = "Pasife Al (Sil)";
            btnDeactivate.BackColor = SoftDeleteButtonColor;
            btnActivate.Enabled = false;
        }
        else
        {
            btnDeactivate.Enabled = !_isBusy;
            btnDeactivate.Text = "Kalıcı Olarak Sil";
            btnDeactivate.BackColor = PermanentDeleteButtonColor;
            btnActivate.Enabled = !_isBusy;
        }
    }
}
