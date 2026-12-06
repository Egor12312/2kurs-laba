namespace _2kurs_7laba {
  partial class Form1 {
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem miFile;
    private System.Windows.Forms.ToolStripMenuItem miImportExcel;
    private System.Windows.Forms.ToolStripMenuItem miImportGoogle;
    private System.Windows.Forms.ToolStripSeparator sep1;
    private System.Windows.Forms.ToolStripMenuItem miExit;
    private System.Windows.Forms.ToolStripMenuItem miData;
    private System.Windows.Forms.ToolStripMenuItem miAddPoint;
    private System.Windows.Forms.ToolStripMenuItem miDeletePoint;
    private System.Windows.Forms.ToolStripMenuItem miGenerate;
    private System.Windows.Forms.ToolStripMenuItem miClear;
    private System.Windows.Forms.ToolStripMenuItem miCalculate;
    private System.Windows.Forms.SplitContainer splitMain;
    private System.Windows.Forms.SplitContainer splitLeft;
    private System.Windows.Forms.DataGridView dgvPoints;
    private System.Windows.Forms.RichTextBox rtbResults;
    private System.Windows.Forms.DataVisualization.Charting.Chart chart1;

    protected override void Dispose(bool disposing)
    {
      if (disposing && (components != null)) components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.components = new System.ComponentModel.Container();
      System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
      System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();

      this.menuStrip1 = new System.Windows.Forms.MenuStrip();
      this.miFile = new System.Windows.Forms.ToolStripMenuItem();
      this.miImportExcel = new System.Windows.Forms.ToolStripMenuItem();
      this.miImportGoogle = new System.Windows.Forms.ToolStripMenuItem();
      this.sep1 = new System.Windows.Forms.ToolStripSeparator();
      this.miExit = new System.Windows.Forms.ToolStripMenuItem();
      this.miData = new System.Windows.Forms.ToolStripMenuItem();
      this.miAddPoint = new System.Windows.Forms.ToolStripMenuItem();
      this.miDeletePoint = new System.Windows.Forms.ToolStripMenuItem();
      this.miGenerate = new System.Windows.Forms.ToolStripMenuItem();
      this.miClear = new System.Windows.Forms.ToolStripMenuItem();
      this.miCalculate = new System.Windows.Forms.ToolStripMenuItem();
      this.splitMain = new System.Windows.Forms.SplitContainer();
      this.splitLeft = new System.Windows.Forms.SplitContainer();
      this.dgvPoints = new System.Windows.Forms.DataGridView();
      this.rtbResults = new System.Windows.Forms.RichTextBox();
      this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();

      ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
      this.splitMain.Panel1.SuspendLayout();
      this.splitMain.Panel2.SuspendLayout();
      this.splitMain.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.splitLeft)).BeginInit();
      this.splitLeft.Panel1.SuspendLayout();
      this.splitLeft.Panel2.SuspendLayout();
      this.splitLeft.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.dgvPoints)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
      this.SuspendLayout();

      this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.miFile, this.miData, this.miCalculate });
      this.menuStrip1.Location = new System.Drawing.Point(0, 0);
      this.menuStrip1.Name = "menuStrip1";
      this.menuStrip1.Size = new System.Drawing.Size(1200, 24);

      this.miFile.Text = "Файл";
      this.miFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.miImportExcel, this.miImportGoogle, this.sep1, this.miExit });

      this.miImportExcel.Text = "Импорт из Excel...";
      this.miImportExcel.Click += new System.EventHandler(this.miImportExcel_Click);

      this.miImportGoogle.Text = "Импорт из Google Sheets...";
      this.miImportGoogle.Click += new System.EventHandler(this.miImportGoogle_Click);

      this.miExit.Text = "Выход";
      this.miExit.Click += new System.EventHandler(this.miExit_Click);

      this.miData.Text = "Данные";
      this.miData.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.miAddPoint, this.miDeletePoint, this.miGenerate, this.miClear });

      this.miAddPoint.Text = "Добавить точку";
      this.miAddPoint.Click += new System.EventHandler(this.miAddPoint_Click);

      this.miDeletePoint.Text = "Удалить выбранную точку";
      this.miDeletePoint.Click += new System.EventHandler(this.miDeletePoint_Click);

      this.miGenerate.Text = "Сгенерировать точки...";
      this.miGenerate.Click += new System.EventHandler(this.miGenerate_Click);

      this.miClear.Text = "Очистить";
      this.miClear.Click += new System.EventHandler(this.miClear_Click);

      this.miCalculate.Text = "Рассчитать";
      this.miCalculate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
      this.miCalculate.Click += new System.EventHandler(this.miCalculate_Click);

      this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
      this.splitMain.Location = new System.Drawing.Point(0, 24);
      this.splitMain.Name = "splitMain";
      this.splitMain.Size = new System.Drawing.Size(1200, 676);
      this.splitMain.Panel1.Controls.Add(this.splitLeft);
      this.splitMain.Panel2.Controls.Add(this.chart1);

      this.splitLeft.Dock = System.Windows.Forms.DockStyle.Fill;
      this.splitLeft.Orientation = System.Windows.Forms.Orientation.Horizontal;
      this.splitLeft.Panel1.Controls.Add(this.dgvPoints);
      this.splitLeft.Panel2.Controls.Add(this.rtbResults);

      this.dgvPoints.Dock = System.Windows.Forms.DockStyle.Fill;
      this.dgvPoints.AllowUserToAddRows = false;
      this.dgvPoints.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
      this.dgvPoints.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dgvPoints.Name = "dgvPoints";
      this.dgvPoints.RowHeadersVisible = false;
      this.dgvPoints.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
      this.dgvPoints.MultiSelect = false;

      this.rtbResults.Dock = System.Windows.Forms.DockStyle.Fill;
      this.rtbResults.Font = new System.Drawing.Font("Consolas", 10F);
      this.rtbResults.Name = "rtbResults";
      this.rtbResults.ReadOnly = true;
      this.rtbResults.BackColor = System.Drawing.Color.White;

      this.chart1.Dock = System.Windows.Forms.DockStyle.Fill;
      chartArea1.Name = "ChartArea1";
      this.chart1.ChartAreas.Add(chartArea1);
      legend1.Name = "Legend1";
      this.chart1.Legends.Add(legend1);
      this.chart1.Name = "chart1";

      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(1200, 700);
      this.Controls.Add(this.splitMain);
      this.Controls.Add(this.menuStrip1);
      this.MainMenuStrip = this.menuStrip1;
      this.Name = "Form1";
      this.Text = "Лабораторная работа №3 — Метод наименьших квадратов";
      this.Load += new System.EventHandler(this.Form1_Load);

      this.splitMain.Panel1.ResumeLayout(false);
      this.splitMain.Panel2.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
      this.splitMain.ResumeLayout(false);

      this.splitLeft.Panel1.ResumeLayout(false);
      this.splitLeft.Panel2.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.splitLeft)).EndInit();
      this.splitLeft.ResumeLayout(false);

      ((System.ComponentModel.ISupportInitialize)(this.dgvPoints)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();
    }
  }
}