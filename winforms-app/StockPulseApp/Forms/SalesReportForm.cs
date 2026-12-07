using StockPulseApp.Models;
using StockPulseApp.Services;

namespace StockPulseApp.Forms;

public partial class SalesReportForm : Form
{
    public SalesReportForm(List<SaleReportRow> sales)
    {
        InitializeComponent();
        ConfigureGrid();

        dgvSales.DataSource = sales;
        lblSummary.Text = sales.Count == 0
            ? "Henüz satış kaydı bulunmuyor."
            : $"Satış Sayısı: {sales.Count:N0}    •    Toplam Satılan Adet: {sales.Sum(s => s.Quantity):N0}    •    Toplam Ciro: {sales.Sum(s => s.TotalAmount):N2} ₺";
    }

    private void ConfigureGrid()
    {
        UiTheme.StyleGrid(dgvSales);
        dgvSales.Columns.AddRange(
            new DataGridViewTextBoxColumn { HeaderText = "Satış No", DataPropertyName = nameof(SaleReportRow.SaleId), Width = 95 },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Tarih / Saat",
                DataPropertyName = nameof(SaleReportRow.SaleDate),
                Width = 165,
                DefaultCellStyle = { Format = "dd.MM.yyyy HH:mm" }
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "İşlemi Yapan",
                DataPropertyName = nameof(SaleReportRow.Seller),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Toplam Adet",
                DataPropertyName = nameof(SaleReportRow.Quantity),
                Width = 115,
                DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            },
            new DataGridViewTextBoxColumn
            {
                HeaderText = "Tutar (₺)",
                DataPropertyName = nameof(SaleReportRow.TotalAmount),
                Width = 140,
                DefaultCellStyle = { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
    }
}
