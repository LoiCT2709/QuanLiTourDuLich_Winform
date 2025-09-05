using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Drawing;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using ClosedXML.Excel;
using System.Xml.Linq;
using BLL;
namespace GUI
{
    public partial class BaoCaovaThongKe : Form
    {
        private Button btnRevenueByMonth;
        private Button btnRevenueByTourType;
        private Button btnTourDistribution;
        private Button btnExportToExcel;
        private Chart chartTourStats;
        private DateTimePicker dateTimePicker1;
        private Label lblTitle;
        private Label lblDateFilter;
        private Label lblRevenueValue;
        private BaoCaoThongKeBLL baoCaoThongKeBLL = new BaoCaoThongKeBLL();

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chartTourStats = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnRevenueByMonth = new System.Windows.Forms.Button();
            this.btnRevenueByTourType = new System.Windows.Forms.Button();
            this.btnTourDistribution = new System.Windows.Forms.Button();
            this.btnExportToExcel = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDateFilter = new System.Windows.Forms.Label();
            this.lblRevenueValue = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTourCountValue = new System.Windows.Forms.Label();
            this.lblRevenue = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chartTourStats)).BeginInit();
            this.SuspendLayout();
            // 
            // chartTourStats
            // 
            this.chartTourStats.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea1.AxisX.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            chartArea1.AxisX.Title = "Danh mục";
            chartArea1.AxisX.TitleFont = new System.Drawing.Font("Segoe UI", 11F);
            chartArea1.AxisY.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            chartArea1.AxisY.Title = "Giá trị";
            chartArea1.AxisY.TitleFont = new System.Drawing.Font("Segoe UI", 11F);
            chartArea1.Name = "ChartArea";
            this.chartTourStats.ChartAreas.Add(chartArea1);
            this.chartTourStats.Location = new System.Drawing.Point(20, 60);
            this.chartTourStats.Name = "chartTourStats";
            series1.ChartArea = "ChartArea";
            series1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            series1.Name = "Tours";
            this.chartTourStats.Series.Add(series1);
            this.chartTourStats.Size = new System.Drawing.Size(552, 230);
            this.chartTourStats.TabIndex = 1;
            this.chartTourStats.Click += new System.EventHandler(this.BaoCaovaThongKe_Load);
            // 
            // btnRevenueByMonth
            // 
            this.btnRevenueByMonth.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRevenueByMonth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnRevenueByMonth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRevenueByMonth.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRevenueByMonth.ForeColor = System.Drawing.Color.White;
            this.btnRevenueByMonth.Location = new System.Drawing.Point(602, 60);
            this.btnRevenueByMonth.Name = "btnRevenueByMonth";
            this.btnRevenueByMonth.Size = new System.Drawing.Size(150, 35);
            this.btnRevenueByMonth.TabIndex = 2;
            this.btnRevenueByMonth.Text = "Doanh thu tháng";
            this.btnRevenueByMonth.UseVisualStyleBackColor = false;
            this.btnRevenueByMonth.Click += new System.EventHandler(this.btnRevenueByMonth_Click);
            this.btnRevenueByMonth.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            this.btnRevenueByMonth.MouseLeave += new System.EventHandler(this.btn_MouseLeave);
            // 
            // btnRevenueByTourType
            // 
            this.btnRevenueByTourType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRevenueByTourType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnRevenueByTourType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRevenueByTourType.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRevenueByTourType.ForeColor = System.Drawing.Color.White;
            this.btnRevenueByTourType.Location = new System.Drawing.Point(602, 105);
            this.btnRevenueByTourType.Name = "btnRevenueByTourType";
            this.btnRevenueByTourType.Size = new System.Drawing.Size(150, 35);
            this.btnRevenueByTourType.TabIndex = 3;
            this.btnRevenueByTourType.Text = "Doanh thu loại tour";
            this.btnRevenueByTourType.UseVisualStyleBackColor = false;
            this.btnRevenueByTourType.Click += new System.EventHandler(this.btnRevenueByTourType_Click);
            this.btnRevenueByTourType.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            this.btnRevenueByTourType.MouseLeave += new System.EventHandler(this.btn_MouseLeave);
            // 
            // btnTourDistribution
            // 
            this.btnTourDistribution.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTourDistribution.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnTourDistribution.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTourDistribution.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnTourDistribution.ForeColor = System.Drawing.Color.White;
            this.btnTourDistribution.Location = new System.Drawing.Point(602, 150);
            this.btnTourDistribution.Name = "btnTourDistribution";
            this.btnTourDistribution.Size = new System.Drawing.Size(150, 35);
            this.btnTourDistribution.TabIndex = 4;
            this.btnTourDistribution.Text = "Phân bố tour";
            this.btnTourDistribution.UseVisualStyleBackColor = false;
            this.btnTourDistribution.Click += new System.EventHandler(this.btnTourDistribution_Click);
            this.btnTourDistribution.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            this.btnTourDistribution.MouseLeave += new System.EventHandler(this.btn_MouseLeave);
            // 
            // btnExportToExcel
            // 
            this.btnExportToExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportToExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnExportToExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportToExcel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnExportToExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportToExcel.Location = new System.Drawing.Point(602, 281);
            this.btnExportToExcel.Name = "btnExportToExcel";
            this.btnExportToExcel.Size = new System.Drawing.Size(150, 35);
            this.btnExportToExcel.TabIndex = 6;
            this.btnExportToExcel.Text = "Xuất Excel";
            this.btnExportToExcel.UseVisualStyleBackColor = false;
            this.btnExportToExcel.Click += new System.EventHandler(this.btnExportToExcel_Click);
            this.btnExportToExcel.MouseEnter += new System.EventHandler(this.btnExportToPDF_MouseEnter);
            this.btnExportToExcel.MouseLeave += new System.EventHandler(this.btnExportToPDF_MouseLeave);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dateTimePicker1.CustomFormat = "yyyy";
            this.dateTimePicker1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker1.Location = new System.Drawing.Point(602, 220);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.ShowUpDown = true;
            this.dateTimePicker1.Size = new System.Drawing.Size(150, 27);
            this.dateTimePicker1.TabIndex = 8;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(231, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Báo Cáo và Thống Kê";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // lblDateFilter
            // 
            this.lblDateFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDateFilter.AutoSize = true;
            this.lblDateFilter.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDateFilter.Location = new System.Drawing.Point(602, 195);
            this.lblDateFilter.Name = "lblDateFilter";
            this.lblDateFilter.Size = new System.Drawing.Size(109, 20);
            this.lblDateFilter.TabIndex = 7;
            this.lblDateFilter.Text = "Chọn thời gian:";
            this.lblDateFilter.Click += new System.EventHandler(this.lblDateFilter_Click);
            // 
            // lblRevenueValue
            // 
            this.lblRevenueValue.Location = new System.Drawing.Point(0, 0);
            this.lblRevenueValue.Name = "lblRevenueValue";
            this.lblRevenueValue.Size = new System.Drawing.Size(100, 23);
            this.lblRevenueValue.TabIndex = 0;
            this.lblRevenueValue.Click += new System.EventHandler(this.lblRevenueValue_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(22, 536);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 19);
            this.label1.TabIndex = 9;
            this.label1.Text = "Tổng doanh thu:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblTourCountValue
            // 
            this.lblTourCountValue.AutoSize = true;
            this.lblTourCountValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTourCountValue.Location = new System.Drawing.Point(49, 566);
            this.lblTourCountValue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTourCountValue.Name = "lblTourCountValue";
            this.lblTourCountValue.Size = new System.Drawing.Size(63, 19);
            this.lblTourCountValue.TabIndex = 10;
            this.lblTourCountValue.Text = "Số lượng";
            this.lblTourCountValue.Click += new System.EventHandler(this.lblTourCountValue_Click);
            // 
            // lblRevenue
            // 
            this.lblRevenue.AutoSize = true;
            this.lblRevenue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRevenue.Location = new System.Drawing.Point(49, 595);
            this.lblRevenue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRevenue.Name = "lblRevenue";
            this.lblRevenue.Size = new System.Drawing.Size(45, 19);
            this.lblRevenue.TabIndex = 11;
            this.lblRevenue.Text = "label2";
            this.lblRevenue.Click += new System.EventHandler(this.lblRevenue_Click);
            // 
            // BaoCaovaThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(802, 629);
            this.Controls.Add(this.lblRevenue);
            this.Controls.Add(this.lblTourCountValue);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.chartTourStats);
            this.Controls.Add(this.btnRevenueByMonth);
            this.Controls.Add(this.btnRevenueByTourType);
            this.Controls.Add(this.btnTourDistribution);
            this.Controls.Add(this.btnExportToExcel);
            this.Controls.Add(this.lblDateFilter);
            this.Controls.Add(this.dateTimePicker1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "BaoCaovaThongKe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo Cáo và Thống Kê";
            this.Load += new System.EventHandler(this.BaoCaovaThongKe_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartTourStats)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void BaoCaovaThongKe_Load(object sender, EventArgs e)
        {
            // Hiển thị dữ liệu mặc định khi form được tải
            LoadChartData("Month");
            UpdateStatistics();
        }

        private void btnRevenueByMonth_Click(object sender, EventArgs e)
        {
            LoadChartData("Month");
            UpdateStatistics();
        }

        private void btnRevenueByTourType_Click(object sender, EventArgs e)
        {
            LoadChartData("TourType");
            UpdateStatistics();
        }

        private void btnTourDistribution_Click(object sender, EventArgs e)
        {
            LoadChartData("Distribution");
            UpdateStatistics();
        }

        //private void btnExportToPDF_Click(object sender, EventArgs e)
        //{
        //    using (SaveFileDialog sfd = new SaveFileDialog())
        //    {
        //        sfd.Filter = "PDF Files|*.pdf";
        //        sfd.Title = "Lưu báo cáo dưới dạng PDF";
        //        sfd.FileName = $"BaoCaoThongKe_{DateTime.Now:yyyyMMdd}.pdf";

        //        if (sfd.ShowDialog() == DialogResult.OK)
        //        {
        //            using (var writer = new PdfWriter(sfd.FileName))
        //            {
        //                using (var pdf = new PdfDocument(writer))
        //                {
        //                    var document = new Document(pdf);
        //                    document.Add(new Paragraph("BÁO CÁO VÀ THỐNG KÊ")
        //                        .SetFontSize(16)

        //                        .SetTextAlignment(TextAlignment.CENTER));
        //                    document.Add(new Paragraph($"Thời gian: {dateTimePicker1.Value:MM/yyyy}")
        //                        .SetFontSize(12));
        //                    document.Add(new Paragraph("\n"));

        //                    document.Add(new Paragraph("Thống kê hiện tại:")
        //                        .SetFontSize(12));
        //                    document.Add(new Paragraph($"Số lượng: {lblTourCountValue.Text.Replace("Số lượng: ", "")}"));
        //                    document.Add(new Paragraph($"Doanh thu: {lblRevenue.Text.Replace("Doanh thu: ", "")}"));

        //                    document.Close();
        //                }
        //            }
        //            MessageBox.Show("Xuất báo cáo PDF thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //        }
        //    }
        //}

        private void btnExportToExcel_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Files|*.xlsx";
                sfd.Title = "Lưu báo cáo dưới dạng Excel";
                sfd.FileName = $"BaoCaoThongKe_{DateTime.Now:yyyyMMdd}.xlsx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Báo Cáo Thống Kê");
                        worksheet.Cell(1, 1).Value = "BÁO CÁO VÀ THỐNG KÊ";
                        worksheet.Cell(1, 1).Style.Font.Bold = true;
                        worksheet.Cell(1, 1).Style.Font.FontSize = 16;
                        worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        worksheet.Range(1, 1, 1, 2).Merge();

                        worksheet.Cell(2, 1).Value = $"Thời gian: {dateTimePicker1.Value:MM/yyyy}";
                        worksheet.Cell(2, 1).Style.Font.FontSize = 12;

                        worksheet.Cell(4, 1).Value = "Thống kê hiện tại:";
                        worksheet.Cell(4, 1).Style.Font.Bold = true;
                        worksheet.Cell(5, 1).Value = "Số lượng";
                        worksheet.Cell(5, 2).Value = lblTourCountValue.Text.Replace("Số lượng: ", "");
                        worksheet.Cell(6, 1).Value = "Doanh thu";
                        worksheet.Cell(6, 2).Value = lblRevenue.Text.Replace("Doanh thu: ", "");

                        worksheet.Columns().AdjustToContents();
                        workbook.SaveAs(sfd.FileName);
                    }
                    MessageBox.Show("Xuất báo cáo Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void LoadChartData(string type)
        {
            // Xóa dữ liệu cũ
            chartTourStats.Series["Tours"].Points.Clear();

            // Cập nhật loại biểu đồ và tiêu đề trục
            if (type == "Month")
            {
                chartTourStats.Series["Tours"].ChartType = SeriesChartType.Column;
                chartTourStats.ChartAreas[0].AxisX.Title = "Tháng";
                chartTourStats.ChartAreas[0].AxisY.Title = "Doanh thu (triệu VNĐ)";
                var data = GetRevenueByMonth();
                foreach (var item in data)
                {
                    chartTourStats.Series["Tours"].Points.AddXY(item.Month, item.Revenue / 1000000); // Chia cho 1 triệu để hiển thị đơn vị triệu VNĐ
                }
            }
            else if (type == "TourType")
            {
                chartTourStats.Series["Tours"].ChartType = SeriesChartType.Pie;
                chartTourStats.ChartAreas[0].AxisX.Title = "";
                chartTourStats.ChartAreas[0].AxisY.Title = "";
                var data = GetRevenueByTourType();
                foreach (var item in data)
                {
                    var point = chartTourStats.Series["Tours"].Points.Add(item.Revenue / 1000000);
                    point.Label = $"{item.TourType}: {item.Revenue / 1000000:F2} triệu VNĐ";
                    point.LegendText = item.TourType;
                }
            }
            else if (type == "Distribution")
            {
                chartTourStats.Series["Tours"].ChartType = SeriesChartType.Column;
                chartTourStats.ChartAreas[0].AxisX.Title = "Mã tour";
                chartTourStats.ChartAreas[0].AxisY.Title = "Số lượng tour";
                var data = GetTourDistribution();
                foreach (var item in data)
                {
                    int pointIndex = chartTourStats.Series["Tours"].Points.AddXY(item.TourNumber, item.Count);
                    chartTourStats.Series["Tours"].Points[pointIndex].ToolTip = item.TourName;
                }
            }
        }

        private void UpdateStatistics()
        {
            (int TourCount, double Revenue) doanhThu = baoCaoThongKeBLL.getTotalRevenue();
            // Cập nhật số liệu thống kê (giả lập dựa trên dữ liệu hiện tại)
            lblTourCountValue.Text = "Số lượng: " + doanhThu.TourCount.ToString();
            lblRevenue.Text = "Doanh thu: " + doanhThu.Revenue.ToString() + " VNĐ";
        }

        private List<(string Month, double Revenue)> GetRevenueByMonth()
        {
            return baoCaoThongKeBLL.getRevenueByMonths(dateTimePicker1.Value.Year);
        }

        private List<(string TourType, double Revenue)> GetRevenueByTourType()
        {
            return baoCaoThongKeBLL.getRevenueByTypes();
        }

        private List<(int TourNumber, int Count, string TourName)> GetTourDistribution()
        {
            return baoCaoThongKeBLL.getCompletedOrdersByTour();
        }

        // Thêm các sự kiện Hover
        private void btn_MouseEnter(object sender, System.EventArgs e)
        {
            Button btn = sender as Button;
            btn.BackColor = System.Drawing.Color.FromArgb(41, 128, 185); // #2980B9
        }

        private void btn_MouseLeave(object sender, System.EventArgs e)
        {
            Button btn = sender as Button;
            btn.BackColor = System.Drawing.Color.FromArgb(52, 152, 219); // #3498DB
        }

        private void btnExportToPDF_MouseEnter(object sender, System.EventArgs e)
        {
            Button btn = sender as Button;
            btn.BackColor = System.Drawing.Color.FromArgb(33, 147, 81); // #219351
        }

        private void btnExportToPDF_MouseLeave(object sender, System.EventArgs e)
        {
            Button btn = sender as Button;
            btn.BackColor = System.Drawing.Color.FromArgb(39, 174, 96); // #27AE60
        }

        private Label label1;
        private Label lblTourCountValue;
        private Label lblRevenue;
    }
}