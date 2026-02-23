using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using VoraPOS.Core.helpers;
using VoraPOS.Core.models;

namespace VoraPOS.Features.Reports
{
    public partial class ReportsPage : Page
    {
        // Set the exchange rate here so it's easy to update later
        private readonly decimal ExchangeRate = 89500m;

        public ReportsPage()
        {
            InitializeComponent();
            LoadReportHistory();
        }

        private void LoadReportHistory()
        {
            try
            {
                // Pulling historical data from Vora_stage1 database
                string sql = "SELECT * FROM dbo.DailyReports ORDER BY ReportDate DESC";
                var reports = DatabaseHelper.LoadData<DailyReport>(sql);
                dgReports.ItemsSource = reports;

                if (reports.Count > 0)
                {
                    var latest = reports[0];

                    // Revenue and Net Profit are native USD, but Expenses are native LL
                    lblGrossUSD.Text = $"${latest.GrossRevenue:N2}";
                    lblGrossLL.Text = $"{latest.GrossRevenueLL:N0} L.L.";

                    lblExpensesUSD.Text = $"${latest.TotalExpensesUSD:N2}"; // Converted for UI
                    lblExpensesLL.Text = $"{latest.TotalExpenses:N0} L.L."; // Native DB Value

                    lblNetUSD.Text = $"${latest.NetProfit:N2}";
                    lblNetLL.Text = $"{latest.NetProfitLL:N0} L.L.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Load Error: " + ex.Message);
            }
        }

        private void GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 1. Check if a report for today already exists
                string checkSql = "SELECT COUNT(*) FROM dbo.DailyReports WHERE CAST(ReportDate AS DATE) = CAST(GETDATE() AS DATE)";
                int existingReports = DatabaseHelper.ExecuteScalar<int>(checkSql);

                if (existingReports > 0)
                {
                    if (MessageBox.Show("A report for today already exists. Overwrite it?", "Duplicate Found", MessageBoxButton.YesNo) == MessageBoxResult.No)
                        return;

                    DatabaseHelper.Execute("DELETE FROM dbo.DailyReports WHERE CAST(ReportDate AS DATE) = CAST(GETDATE() AS DATE)");
                }

                // 2. Aggregate Data
                // Revenue is in USD
                decimal revenueUSD = DatabaseHelper.ExecuteScalar<decimal>(
                    "SELECT ISNULL(SUM(TotalAmount), 0) FROM dbo.Sales WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)");

                int count = DatabaseHelper.ExecuteScalar<int>(
                    "SELECT COUNT(*) FROM dbo.Sales WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)");

                // Expenses are in L.L. natively from the dbo.Expenses table
                decimal expensesLL = DatabaseHelper.ExecuteScalar<decimal>(
                    "SELECT ISNULL(SUM(Amount), 0) FROM dbo.Expenses WHERE CAST(ExpenseDate AS DATE) = CAST(GETDATE() AS DATE)");

                // Calculate Net Profit safely (USD minus Converted USD)
                decimal netProfitUSD = revenueUSD - (expensesLL / ExchangeRate);

                // 3. Create the report object
                var report = new DailyReport
                {
                    ReportDate = DateTime.Today,
                    TotalSalesCount = count,
                    GrossRevenue = revenueUSD, // Saves as USD
                    TotalExpenses = expensesLL, // SAVES NATIVELY AS L.L.
                    NetProfit = netProfitUSD, // Saves as USD
                    ReportStatus = "Closed"
                };

                // 4. Save to SQL Server
                string sql = @"INSERT INTO dbo.DailyReports (ReportDate, TotalSalesCount, GrossRevenue, TotalExpenses, NetProfit, ReportStatus) 
                               VALUES (@ReportDate, @TotalSalesCount, @GrossRevenue, @TotalExpenses, @NetProfit, @ReportStatus)";

                DatabaseHelper.Execute(sql, report);

                MessageBox.Show("Today's Report Generated Successfully!", "Success");
                LoadReportHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Aggregation Error: " + ex.Message);
            }
        }

        private void PrintReport_Click(object sender, RoutedEventArgs e)
        {
            if (dgReports.SelectedItem is DailyReport report)
            {
                PrintDialog pd = new PrintDialog();
                if (pd.ShowDialog() == true)
                {
                    DrawingVisual visual = new DrawingVisual();
                    using (DrawingContext dc = visual.RenderOpen())
                    {
                        Typeface font = new Typeface("Courier New");
                        double y = 20;

                        dc.DrawText(FormatText("VORA POS - DAILY REPORT", 14, font), new Point(40, y)); y += 40;
                        dc.DrawText(FormatText($"Date:     {report.ReportDate:yyyy-MM-dd}", 10, font), new Point(10, y)); y += 25;
                        dc.DrawText(FormatText($"Orders:   {report.TotalSalesCount}", 10, font), new Point(10, y)); y += 20;

                        dc.DrawText(GetSeparator(font), new Point(10, y)); y += 20;

                        dc.DrawText(FormatText($"REVENUE:  ${report.GrossRevenue:N2} | {report.GrossRevenueLL:N0} LL", 10, font), new Point(10, y)); y += 20;
                        dc.DrawText(FormatText($"EXPENSES: ${report.TotalExpensesUSD:N2} | {report.TotalExpenses:N0} LL", 10, font), new Point(10, y)); y += 25;

                        dc.DrawText(FormatText($"NET:      ${report.NetProfit:N2} | {report.NetProfitLL:N0} LL", 12, font), new Point(10, y));
                    }
                    pd.PrintVisual(visual, "DailyReport_Print");
                }
            }
        }

        // --- HELPER METHODS ---

        private FormattedText FormatText(string text, double size, Typeface font) =>
            new FormattedText(text, System.Globalization.CultureInfo.CurrentCulture, FlowDirection.LeftToRight, font, size, Brushes.Black, 1.0);

        private FormattedText GetSeparator(Typeface font) =>
            FormatText("------------------------------------", 10, font);
    }
}