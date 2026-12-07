using Kirtasiye.Core.Interfaces;
using Kirtasiye.UI.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace Kirtasiye.UI;

public partial class MainForm : Form
{
    private static readonly Color DefaultMenuColor = Color.FromArgb(15, 23, 42);
    private static readonly Color ActiveMenuColor = Color.FromArgb(37, 99, 235);

    private readonly IServiceProvider _serviceProvider;
    private readonly IStockAlertService _stockAlertService;
    private readonly ICurrentUserContext _currentUserContext;
    private Form? _activeChildForm;

    public MainForm(
        IServiceProvider serviceProvider,
        IStockAlertService stockAlertService,
        ICurrentUserContext currentUserContext)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        _stockAlertService = stockAlertService ?? throw new ArgumentNullException(nameof(stockAlertService));
        _currentUserContext = currentUserContext ?? throw new ArgumentNullException(nameof(currentUserContext));

        InitializeComponent();

        Load += MainForm_Load;
        FormClosed += MainForm_FormClosed;
        btnLowStockBadge.Click += BtnLowStockBadge_Click;
        btnMenuProducts.Click += (_, _) => OpenChildForm<ProductListForm>(btnMenuProducts);
        btnMenuCategories.Click += (_, _) => OpenChildForm<CategoryForm>(btnMenuCategories);
        btnMenuQuickSale.Click += (_, _) => OpenChildForm<PosForm>(btnMenuQuickSale);
        btnMenuStockEntry.Click += (_, _) => OpenChildForm<StockEntryForm>(btnMenuStockEntry);
        btnMenuDailyReport.Click += (_, _) => OpenChildForm<DailyReportForm>(btnMenuDailyReport);
        btnMenuSaleReturn.Click += (_, _) => ShowPendingPhaseInfo("Satış İade", "Faz 4");
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        lblCurrentUser.Text = $"Kullanıcı: {_currentUserContext.DisplayName}";
        _stockAlertService.StockChanged += OnStockChanged;
        await RefreshLowStockAlertAsync();
        OpenChildForm<PosForm>(btnMenuQuickSale);
    }

    private void OnStockChanged()
    {
        if (IsDisposed || !IsHandleCreated)
        {
            return;
        }

        _ = InvokeAsync(async _ =>
        {
            if (!IsDisposed && IsHandleCreated)
            {
                await RefreshLowStockAlertAsync();
            }
        });
    }

    private async Task RefreshLowStockAlertAsync()
    {
        try
        {
            var count = await _stockAlertService.GetLowStockCountAsync();
            if (IsDisposed || !IsHandleCreated)
            {
                return;
            }

            btnLowStockBadge.Text = $"Kritik Stok: {count}";
            btnLowStockBadge.Visible = count > 0;
        }
        catch
        {
            if (!IsDisposed && IsHandleCreated)
            {
                btnLowStockBadge.Text = "Kritik Stok: -";
                btnLowStockBadge.Visible = true;
            }
        }
    }

    private void BtnLowStockBadge_Click(object? sender, EventArgs e)
    {
        OpenChildForm<ProductListForm>(btnMenuProducts, form => form.SetInitialLowStockOnly(true));
    }

    private void OpenChildForm<TForm>(Button? menuButton = null, Action<TForm>? configure = null)
        where TForm : Form
    {
        CloseActiveChildForm();

        var childForm = _serviceProvider.GetRequiredService<TForm>();
        childForm.TopLevel = false;
        childForm.FormBorderStyle = FormBorderStyle.None;
        childForm.Dock = DockStyle.Fill;

        configure?.Invoke(childForm);

        _activeChildForm = childForm;
        panelContent.Controls.Add(childForm);
        childForm.Show();

        HighlightMenuButton(menuButton);
    }

    private void CloseActiveChildForm()
    {
        if (_activeChildForm is null)
        {
            return;
        }

        panelContent.Controls.Remove(_activeChildForm);

        if (!_activeChildForm.IsDisposed)
        {
            _activeChildForm.Close();
            _activeChildForm.Dispose();
        }

        _activeChildForm = null;
    }

    private void HighlightMenuButton(Button? activeButton)
    {
        Button[] menuButtons =
        [
            btnMenuQuickSale,
            btnMenuProducts,
            btnMenuCategories,
            btnMenuStockEntry,
            btnMenuDailyReport,
            btnMenuSaleReturn
        ];

        foreach (var button in menuButtons)
        {
            button.BackColor = ReferenceEquals(button, activeButton)
                ? ActiveMenuColor
                : DefaultMenuColor;
        }
    }

    private void ShowPendingPhaseInfo(string screenName, string phaseName)
    {
        MessageBox.Show(
            this,
            $"'{screenName}' ekranı {phaseName} kapsamında geliştirilecektir.",
            "Bilgi",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _stockAlertService.StockChanged -= OnStockChanged;
        CloseActiveChildForm();
    }
}
