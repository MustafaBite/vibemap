using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using VibeMap.Utils;

namespace VibeMap.Services
{
    /// <summary>
    /// Generates PDF reports for user activity lists and summary statistics
    /// using DevExpress Printing / GridControl export capabilities.
    /// </summary>
    public static class PdfReportService
    {
        public static string ExportUserActivityReport(string username, string statusFilter = null, string title = null)
        {
            string reportsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports");
            if (!Directory.Exists(reportsDir))
                Directory.CreateDirectory(reportsDir);

            string safeName = string.IsNullOrWhiteSpace(statusFilter) ? "TumAktiviteler" : statusFilter.Replace(" ", "_");
            string defaultFileName = $"VibeMap_Rapor_{username}_{safeName}_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "PDF Raporunu Kaydet";
                sfd.Filter = "PDF Dosyası (*.pdf)|*.pdf";
                sfd.InitialDirectory = reportsDir;
                sfd.FileName = defaultFileName;

                if (sfd.ShowDialog() != DialogResult.OK)
                    return null;

                DataTable dt = FetchUserActions(username, statusFilter);
                string reportTitle = string.IsNullOrWhiteSpace(title)
                    ? $"VibeMap Kullanıcı Raporu — {username}"
                    : $"VibeMap — {title} ({username})";

                ExportDataTableToPdf(dt, reportTitle, sfd.FileName);
                return sfd.FileName;
            }
        }

        private static DataTable FetchUserActions(string username, string statusFilter)
        {
            var dt = new DataTable();
            using (var con = DbConnection.GetUserConnection())
            {
                con.Open();
                string sql = string.IsNullOrWhiteSpace(statusFilter)
                    ? "SELECT Category AS 'Kategori', Title AS 'Başlık', Status AS 'Liste', Timestamp AS 'Tarih' FROM UserActions WHERE Username = @u ORDER BY Timestamp DESC"
                    : "SELECT Category AS 'Kategori', Title AS 'Başlık', Status AS 'Liste', Timestamp AS 'Tarih' FROM UserActions WHERE Username = @u AND Status = @s ORDER BY Timestamp DESC";

                using (var cmd = new SQLiteCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    if (!string.IsNullOrWhiteSpace(statusFilter))
                        cmd.Parameters.AddWithValue("@s", statusFilter);

                    using (var adapter = new SQLiteDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        private static void ExportDataTableToPdf(DataTable dt, string reportTitle, string filePath)
        {
            using (var hostForm = new Form { Visible = false, Width = 900, Height = 600 })
            using (var grid = new GridControl { Dock = DockStyle.Fill })
            using (var view = new GridView(grid))
            {
                grid.MainView = view;
                grid.ViewCollection.Add(view);
                hostForm.Controls.Add(grid);
                grid.BindingContext = new BindingContext();
                grid.DataSource = dt;
                grid.ForceInitialize();
                view.PopulateColumns();
                view.OptionsPrint.AutoWidth = true;
                view.OptionsPrint.PrintHeader = true;
                view.OptionsView.ShowGroupPanel = false;
                view.AppearancePrint.HeaderPanel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                view.AppearancePrint.Row.Font = new Font("Segoe UI", 9);

                var ps = new PrintingSystem();
                var link = new PrintableComponentLink(ps)
                {
                    Component = grid,
                    Landscape = false
                };

                link.CreateReportHeaderArea += (s, e) =>
                {
                    e.Graph.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                    e.Graph.StringFormat = new BrickStringFormat(StringAlignment.Near);
                    e.Graph.DrawString(
                        reportTitle,
                        Color.FromArgb(36, 94, 207),
                        new RectangleF(0, 0, e.Graph.ClientPageSize.Width, 30),
                        BorderSide.None);

                    e.Graph.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                    e.Graph.DrawString(
                        $"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm} | Toplam Kayıt: {dt.Rows.Count}",
                        Color.Gray,
                        new RectangleF(0, 30, e.Graph.ClientPageSize.Width, 20),
                        BorderSide.None);
                };

                link.CreateDocument();
                link.ExportToPdf(filePath);
            }
        }
    }
}
