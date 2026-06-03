namespace ToyStoreApp
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblLogin = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnGuest = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblLogin
            this.lblLogin.Text = "Логин:";
            this.lblLogin.Location = new System.Drawing.Point(40, 35);
            this.lblLogin.Size = new System.Drawing.Size(80, 25);
            this.lblLogin.Font = new System.Drawing.Font("Arial", 10);

            // lblPassword
            this.lblPassword.Text = "Пароль:";
            this.lblPassword.Location = new System.Drawing.Point(40, 75);
            this.lblPassword.Size = new System.Drawing.Size(80, 25);
            this.lblPassword.Font = new System.Drawing.Font("Arial", 10);

            // txtLogin
            this.txtLogin.Location = new System.Drawing.Point(130, 33);
            this.txtLogin.Size = new System.Drawing.Size(200, 23);
            this.txtLogin.Font = new System.Drawing.Font("Arial", 10);

            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(130, 73);
            this.txtPassword.Size = new System.Drawing.Size(200, 23);
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Font = new System.Drawing.Font("Arial", 10);

            // btnLogin
            this.btnLogin.Text = "Войти";
            this.btnLogin.Location = new System.Drawing.Point(130, 120);
            this.btnLogin.Size = new System.Drawing.Size(90, 35);
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(222, 184, 135);
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Arial", 10);
            this.btnLogin.Click += new System.EventHandler(this.BtnLogin_Click);

            // btnGuest
            this.btnGuest.Text = "Гость";
            this.btnGuest.Location = new System.Drawing.Point(240, 120);
            this.btnGuest.Size = new System.Drawing.Size(90, 35);
            this.btnGuest.BackColor = System.Drawing.Color.LightGray;
            this.btnGuest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuest.Font = new System.Drawing.Font("Arial", 10);
            this.btnGuest.Click += new System.EventHandler(this.BtnGuest_Click);

            // LoginForm
            this.ClientSize = new System.Drawing.Size(380, 190);
            this.Text = "Авторизация - Мир Игрушек";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnGuest);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnGuest;
    }
    #endregion
}