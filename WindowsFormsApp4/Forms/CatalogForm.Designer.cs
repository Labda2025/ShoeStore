namespace ShoeStore.Forms
{
    partial class CatalogForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader   = new System.Windows.Forms.Panel();
            this.lblTitle      = new System.Windows.Forms.Label();
            this.lblUserInfo   = new System.Windows.Forms.Label();
            this.btnLogout     = new System.Windows.Forms.Button();
            this.panelControls = new System.Windows.Forms.Panel();
            this.lblSearch     = new System.Windows.Forms.Label();
            this.txtSearch     = new System.Windows.Forms.TextBox();
            this.btnClearSearch = new System.Windows.Forms.Button();
            this.btnSortAsc    = new System.Windows.Forms.Button();
            this.btnSortDesc   = new System.Windows.Forms.Button();
            this.btnReset      = new System.Windows.Forms.Button();
            this.flowCards     = new System.Windows.Forms.FlowLayoutPanel();
            this.panelHeader.SuspendLayout();
            this.panelControls.SuspendLayout();
            this.SuspendLayout();

            // ── Header ────────────────────────────────────────────────────
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 68;
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(22, 33, 62);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.lblUserInfo);
            this.panelHeader.Controls.Add(this.btnLogout);

            this.lblTitle.Text = "SHOE STORE  —  Каталог обуви";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(18, 10);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Name = "lblTitle";

            this.lblUserInfo.Text = "";
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(170, 195, 240);
            this.lblUserInfo.Location = new System.Drawing.Point(18, 40);
            this.lblUserInfo.AutoSize = true;
            this.lblUserInfo.Name = "lblUserInfo";

            this.btnLogout.Text = "Выход";
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(180, 50, 55);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Size = new System.Drawing.Size(90, 36);
            this.btnLogout.Location = new System.Drawing.Point(1290, 16);
            this.btnLogout.Anchor = System.Windows.Forms.AnchorStyles.Top
                                  | System.Windows.Forms.AnchorStyles.Right;
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // ── Controls bar ──────────────────────────────────────────────
            this.panelControls.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControls.Height = 58;
            this.panelControls.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.panelControls.Name = "panelControls";
            this.panelControls.Controls.Add(this.lblSearch);
            this.panelControls.Controls.Add(this.txtSearch);
            this.panelControls.Controls.Add(this.btnClearSearch);
            this.panelControls.Controls.Add(this.btnSortAsc);
            this.panelControls.Controls.Add(this.btnSortDesc);
            this.panelControls.Controls.Add(this.btnReset);

            this.lblSearch.Text = "Поиск:";
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(60, 60, 70);
            this.lblSearch.Location = new System.Drawing.Point(14, 18);
            this.lblSearch.AutoSize = true;
            this.lblSearch.Name = "lblSearch";

            this.txtSearch.Location = new System.Drawing.Point(70, 14);
            this.txtSearch.Size = new System.Drawing.Size(240, 26);
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.BackColor = System.Drawing.Color.White;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            this.btnClearSearch.Text = "✕";
            this.btnClearSearch.Location = new System.Drawing.Point(318, 14);
            this.btnClearSearch.Size = new System.Drawing.Size(28, 26);
            this.btnClearSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearSearch.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnClearSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearSearch.Name = "btnClearSearch";
            this.btnClearSearch.Click += new System.EventHandler(this.btnClearSearch_Click);

            this.btnSortAsc.Text = "Цена ↑";
            this.btnSortAsc.Location = new System.Drawing.Point(370, 13);
            this.btnSortAsc.Size = new System.Drawing.Size(100, 30);
            this.btnSortAsc.BackColor = System.Drawing.Color.FromArgb(90, 140, 210);
            this.btnSortAsc.ForeColor = System.Drawing.Color.White;
            this.btnSortAsc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSortAsc.FlatAppearance.BorderSize = 0;
            this.btnSortAsc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSortAsc.Name = "btnSortAsc";
            this.btnSortAsc.Click += new System.EventHandler(this.btnSortAsc_Click);

            this.btnSortDesc.Text = "Цена ↓";
            this.btnSortDesc.Location = new System.Drawing.Point(478, 13);
            this.btnSortDesc.Size = new System.Drawing.Size(100, 30);
            this.btnSortDesc.BackColor = System.Drawing.Color.FromArgb(210, 90, 90);
            this.btnSortDesc.ForeColor = System.Drawing.Color.White;
            this.btnSortDesc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSortDesc.FlatAppearance.BorderSize = 0;
            this.btnSortDesc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSortDesc.Name = "btnSortDesc";
            this.btnSortDesc.Click += new System.EventHandler(this.btnSortDesc_Click);

            this.btnReset.Text = "Сбросить";
            this.btnReset.Location = new System.Drawing.Point(586, 13);
            this.btnReset.Size = new System.Drawing.Size(95, 30);
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(80, 170, 100);
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.FlatAppearance.BorderSize = 0;
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.Name = "btnReset";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);

            // ── Cards list ────────────────────────────────────────────────
            this.flowCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowCards.AutoScroll = true;
            this.flowCards.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowCards.WrapContents = false;
            this.flowCards.BackColor = System.Drawing.Color.FromArgb(238, 240, 245);
            this.flowCards.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.flowCards.Name = "flowCards";

            // ── Form ──────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 820);
            // Controls добавляем в обратном порядке Dock=Fill/Top
            this.Controls.Add(this.flowCards);
            this.Controls.Add(this.panelControls);
            this.Controls.Add(this.panelHeader);
            this.Name = "CatalogForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ShoeStore — Каталог";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelControls.ResumeLayout(false);
            this.panelControls.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel        panelHeader;
        private System.Windows.Forms.Label        lblTitle;
        private System.Windows.Forms.Label        lblUserInfo;
        private System.Windows.Forms.Button       btnLogout;
        private System.Windows.Forms.Panel        panelControls;
        private System.Windows.Forms.Label        lblSearch;
        private System.Windows.Forms.TextBox      txtSearch;
        private System.Windows.Forms.Button       btnClearSearch;
        private System.Windows.Forms.Button       btnSortAsc;
        private System.Windows.Forms.Button       btnSortDesc;
        private System.Windows.Forms.Button       btnReset;
        private System.Windows.Forms.FlowLayoutPanel flowCards;
    }
}
