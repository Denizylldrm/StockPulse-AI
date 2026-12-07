using StockPulseApp.Models;
using StockPulseApp.Services;

namespace StockPulseApp.Forms;

public partial class AddProductForm : Form
{
    private readonly DatabaseService _dbService;
    private readonly int _adminUserId;

    public AddProductForm(
        DatabaseService dbService,
        int adminUserId,
        List<LookupItem> categories,
        List<LookupItem> suppliers)
    {
        InitializeComponent();
        _dbService = dbService;
        _adminUserId = adminUserId;

        cmbCategory.DisplayMember = nameof(LookupItem.Name);
        cmbCategory.ValueMember = nameof(LookupItem.Id);
        cmbCategory.DataSource = categories;

        cmbSupplier.DisplayMember = nameof(LookupItem.Name);
        cmbSupplier.ValueMember = nameof(LookupItem.Id);
        cmbSupplier.DataSource = suppliers;

        AcceptButton = btnSave;
        btnSave.Click += BtnSave_Click;
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        lblError.Text = string.Empty;

        string sku = txtSku.Text.Trim();
        string name = txtName.Text.Trim();

        if (string.IsNullOrWhiteSpace(sku) || string.IsNullOrWhiteSpace(name))
        {
            lblError.Text = "SKU kodu ve ürün adı boş bırakılamaz.";
            return;
        }

        if (cmbCategory.SelectedItem is not LookupItem selectedCategory ||
            cmbSupplier.SelectedItem is not LookupItem selectedSupplier)
        {
            lblError.Text = "Lütfen kategori ve tedarikçi seçin.";
            return;
        }

        var product = new NewProduct(
            sku,
            name,
            selectedCategory.Id,
            selectedSupplier.Id,
            decimal.Round(nudPrice.Value, 2),
            decimal.Round(nudCost.Value, 2),
            (int)nudStock.Value,
            (int)nudCritical.Value);

        try
        {
            _dbService.CreateProduct(_adminUserId, product);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
        }
    }
}
