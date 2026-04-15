namespace ShoeStore.Forms
{
    partial class LoginForm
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
            this.panelCard = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblLogin = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnGuest = new System.Windows.Forms.Button();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.panelCard.SuspendLayout();
            this.SuspendLayout();

            // ── Brand label (on dark background) ──────────────────────────
            this.lblBrand.Text = "SHOE STORE";
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Size = new System.Drawing.Size(500, 58);
            this.lblBrand.Location = new System.Drawing.Point(0, 38);
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBrand.Name = "lblBrand";

            this.lblTagline.Text = "Управление каталогом обуви";
            this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(160, 185, 230);
            this.lblTagline.Size = new System.Drawing.Size(500, 22);
            this.lblTagline.Location = new System.Drawing.Point(0, 98);
            this.lblTagline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTagline.Name = "lblTagline";

            // ── White card panel ──────────────────────────────────────────
            this.panelCard.Location = new System.Drawing.Point(55, 140);
            this.panelCard.Size = new System.Drawing.Size(390, 400);
            this.panelCard.BackColor = System.Drawing.Color.White;
            this.panelCard.Name = "panelCard";

            // ── Title inside card ─────────────────────────────────────────
            this.lblTitle.Text = "ВХОД В СИСТЕМУ";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(22, 33, 62);
            this.lblTitle.Location = new System.Drawing.Point(0, 28);
            this.lblTitle.Size = new System.Drawing.Size(390, 34);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Name = "lblTitle";

            this.lblSubtitle.Text = "Введите ваши учётные данные";
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(0, 62);
            this.lblSubtitle.Size = new System.Drawing.Size(390, 20);
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSubtitle.Name = "lblSubtitle";

            // ── Login field ───────────────────────────────────────────────
            this.lblLogin.Text = "Логин";
            this.lblLogin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLogin.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);
            this.lblLogin.Location = new System.Drawing.Point(35, 105);
            this.lblLogin.AutoSize = true;
            this.lblLogin.Name = "lblLogin";

            this.txtLogin.Location = new System.Drawing.Point(35, 125);
            this.txtLogin.Size = new System.Drawing.Size(320, 28);
            this.txtLogin.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLogin.BackColor = System.Drawing.Color.FromArgb(248, 249, 252);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.TabIndex = 0;

            // ── Password field ────────────────────────────────────────────
            this.lblPassword.Text = "Пароль";
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);
            this.lblPassword.Location = new System.Drawing.Point(35, 175);
            this.lblPassword.AutoSize = true;
            this.lblPassword.Name = "lblPassword";

            this.txtPassword.Location = new System.Drawing.Point(35, 195);
            this.txtPassword.Size = new System.Drawing.Size(320, 28);
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(248, 249, 252);
            this.txtPassword.PasswordChar = '\u25CF';
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.TabIndex = 1;

            // ── Login button ──────────────────────────────────────────────
            this.btnLogin.Text = "ВОЙТИ";
            this.btnLogin.Location = new System.Drawing.Point(35, 255);
            this.btnLogin.Size = new System.Drawing.Size(320, 46);
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(22, 33, 62);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            // ── Guest button ──────────────────────────────────────────────
            this.btnGuest.Text = "Войти как гость";
            this.btnGuest.Location = new System.Drawing.Point(35, 316);
            this.btnGuest.Size = new System.Drawing.Size(320, 42);
            this.btnGuest.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnGuest.BackColor = System.Drawing.Color.White;
            this.btnGuest.ForeColor = System.Drawing.Color.FromArgb(22, 33, 62);
            this.btnGuest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuest.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(22, 33, 62);
            this.btnGuest.FlatAppearance.BorderSize = 2;
            this.btnGuest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuest.Name = "btnGuest";
            this.btnGuest.TabIndex = 3;
            this.btnGuest.Click += new System.EventHandler(this.btnGuest_Click);

            // ── Add controls to card ──────────────────────────────────────
            this.panelCard.Controls.Add(this.lblTitle);
            this.panelCard.Controls.Add(this.lblSubtitle);
            this.panelCard.Controls.Add(this.lblLogin);
            this.panelCard.Controls.Add(this.txtLogin);
            this.panelCard.Controls.Add(this.lblPassword);
            this.panelCard.Controls.Add(this.txtPassword);
            this.panelCard.Controls.Add(this.btnLogin);
            this.panelCard.Controls.Add(this.btnGuest);

            // ── Form ──────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 590);
            this.BackColor = System.Drawing.Color.FromArgb(22, 33, 62);
            this.Controls.Add(this.lblBrand);
            this.Controls.Add(this.lblTagline);
            this.Controls.Add(this.panelCard);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ShoeStore — Вход";

            this.panelCard.ResumeLayout(false);
            this.panelCard.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblTagline;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnGuest;
    }
}
