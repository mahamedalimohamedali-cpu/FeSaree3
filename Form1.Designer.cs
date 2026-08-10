namespace FeSaree3
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.Txt_GitHupToken = new System.Windows.Forms.TextBox();
            this.Txt_GGeminiAPIKey = new System.Windows.Forms.TextBox();
            this.Txt_RepoName = new System.Windows.Forms.TextBox();
            this.Txt_Path = new System.Windows.Forms.TextBox();
            this.lbl_GetHubToken = new System.Windows.Forms.Label();
            this.lbl_GeminiAPIKey = new System.Windows.Forms.Label();
            this.lbl_RepoName = new System.Windows.Forms.Label();
            this.lbl_Path = new System.Windows.Forms.Label();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.btn_Browse = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.Txt_LinkedIn = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_Start = new System.Windows.Forms.Button();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(192, 365);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(306, 13);
            this.progressBar1.TabIndex = 5;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // Txt_GitHupToken
            // 
            this.Txt_GitHupToken.Location = new System.Drawing.Point(183, 58);
            this.Txt_GitHupToken.Name = "Txt_GitHupToken";
            this.Txt_GitHupToken.PasswordChar = '*';
            this.Txt_GitHupToken.Size = new System.Drawing.Size(315, 20);
            this.Txt_GitHupToken.TabIndex = 6;
            this.Txt_GitHupToken.UseSystemPasswordChar = true;
            this.Txt_GitHupToken.Validating += new System.ComponentModel.CancelEventHandler(this.Txt_GitHupToken_Validating);
            // 
            // Txt_GGeminiAPIKey
            // 
            this.Txt_GGeminiAPIKey.Location = new System.Drawing.Point(183, 100);
            this.Txt_GGeminiAPIKey.Name = "Txt_GGeminiAPIKey";
            this.Txt_GGeminiAPIKey.PasswordChar = '*';
            this.Txt_GGeminiAPIKey.Size = new System.Drawing.Size(315, 20);
            this.Txt_GGeminiAPIKey.TabIndex = 7;
            this.Txt_GGeminiAPIKey.UseSystemPasswordChar = true;
            this.Txt_GGeminiAPIKey.Validating += new System.ComponentModel.CancelEventHandler(this.Txt_GGeminiAPIKey_Validating);
            // 
            // Txt_RepoName
            // 
            this.Txt_RepoName.Location = new System.Drawing.Point(183, 142);
            this.Txt_RepoName.Name = "Txt_RepoName";
            this.Txt_RepoName.Size = new System.Drawing.Size(315, 20);
            this.Txt_RepoName.TabIndex = 8;
            this.Txt_RepoName.Validating += new System.ComponentModel.CancelEventHandler(this.Txt_RepoName_Validating);
            // 
            // Txt_Path
            // 
            this.Txt_Path.Location = new System.Drawing.Point(183, 185);
            this.Txt_Path.Name = "Txt_Path";
            this.Txt_Path.Size = new System.Drawing.Size(315, 20);
            this.Txt_Path.TabIndex = 9;
            this.Txt_Path.Validating += new System.ComponentModel.CancelEventHandler(this.Txt_Path_Validating);
            // 
            // lbl_GetHubToken
            // 
            this.lbl_GetHubToken.AutoSize = true;
            this.lbl_GetHubToken.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_GetHubToken.Location = new System.Drawing.Point(45, 56);
            this.lbl_GetHubToken.Name = "lbl_GetHubToken";
            this.lbl_GetHubToken.Size = new System.Drawing.Size(132, 19);
            this.lbl_GetHubToken.TabIndex = 10;
            this.lbl_GetHubToken.Text = "GitHup Token :";
            // 
            // lbl_GeminiAPIKey
            // 
            this.lbl_GeminiAPIKey.AutoSize = true;
            this.lbl_GeminiAPIKey.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_GeminiAPIKey.Location = new System.Drawing.Point(30, 98);
            this.lbl_GeminiAPIKey.Name = "lbl_GeminiAPIKey";
            this.lbl_GeminiAPIKey.Size = new System.Drawing.Size(147, 19);
            this.lbl_GeminiAPIKey.TabIndex = 11;
            this.lbl_GeminiAPIKey.Text = "Gemini API Key :";
            // 
            // lbl_RepoName
            // 
            this.lbl_RepoName.AutoSize = true;
            this.lbl_RepoName.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_RepoName.Location = new System.Drawing.Point(21, 140);
            this.lbl_RepoName.Name = "lbl_RepoName";
            this.lbl_RepoName.Size = new System.Drawing.Size(160, 19);
            this.lbl_RepoName.TabIndex = 12;
            this.lbl_RepoName.Text = "Repository Name :";
            // 
            // lbl_Path
            // 
            this.lbl_Path.AutoSize = true;
            this.lbl_Path.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Path.Location = new System.Drawing.Point(50, 182);
            this.lbl_Path.Name = "lbl_Path";
            this.lbl_Path.Size = new System.Drawing.Size(127, 19);
            this.lbl_Path.TabIndex = 13;
            this.lbl_Path.Text = "Project Path  :";
            // 
            // btn_Browse
            // 
            this.btn_Browse.Location = new System.Drawing.Point(516, 185);
            this.btn_Browse.Name = "btn_Browse";
            this.btn_Browse.Size = new System.Drawing.Size(75, 23);
            this.btn_Browse.TabIndex = 14;
            this.btn_Browse.Text = "Browse";
            this.btn_Browse.UseVisualStyleBackColor = true;
            this.btn_Browse.Click += new System.EventHandler(this.btn_Browse_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(504, 365);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(24, 13);
            this.label1.TabIndex = 15;
            this.label1.Tag = "0%";
            this.label1.Text = "0%";
            // 
            // Txt_LinkedIn
            // 
            this.Txt_LinkedIn.Location = new System.Drawing.Point(183, 226);
            this.Txt_LinkedIn.Name = "Txt_LinkedIn";
            this.Txt_LinkedIn.Size = new System.Drawing.Size(315, 20);
            this.Txt_LinkedIn.TabIndex = 16;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(81, 224);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 19);
            this.label2.TabIndex = 17;
            this.label2.Text = "Linked In :";
            // 
            // btn_Start
            // 
            this.btn_Start.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Start.Location = new System.Drawing.Point(183, 264);
            this.btn_Start.Name = "btn_Start";
            this.btn_Start.Size = new System.Drawing.Size(135, 56);
            this.btn_Start.TabIndex = 18;
            this.btn_Start.Text = "Start";
            this.btn_Start.UseVisualStyleBackColor = true;
            this.btn_Start.Click += new System.EventHandler(this.btn_Start_Click);
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(597, 12);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(304, 426);
            this.richTextBox1.TabIndex = 19;
            this.richTextBox1.Text = "";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(282, 338);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 13);
            this.label3.TabIndex = 20;
            this.label3.Text = "Up Load in Get Hup";
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Text = "notifyIcon1";
            this.notifyIcon1.Visible = true;
            this.notifyIcon1.BalloonTipClicked += new System.EventHandler(this.notifyIcon1_BalloonTipClicked);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(363, 264);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(135, 56);
            this.button1.TabIndex = 21;
            this.button1.Text = "Restart";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(898, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.btn_Start);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Txt_LinkedIn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_Browse);
            this.Controls.Add(this.lbl_Path);
            this.Controls.Add(this.lbl_RepoName);
            this.Controls.Add(this.lbl_GeminiAPIKey);
            this.Controls.Add(this.lbl_GetHubToken);
            this.Controls.Add(this.Txt_Path);
            this.Controls.Add(this.Txt_RepoName);
            this.Controls.Add(this.Txt_GGeminiAPIKey);
            this.Controls.Add(this.Txt_GitHupToken);
            this.Controls.Add(this.progressBar1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label lbl_GeminiAPIKey;
        private System.Windows.Forms.Label lbl_GetHubToken;
        private System.Windows.Forms.TextBox Txt_Path;
        private System.Windows.Forms.TextBox Txt_RepoName;
        private System.Windows.Forms.TextBox Txt_GGeminiAPIKey;
        private System.Windows.Forms.TextBox Txt_GitHupToken;
        private System.Windows.Forms.Label lbl_Path;
        private System.Windows.Forms.Label lbl_RepoName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_Browse;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox Txt_LinkedIn;
        private System.Windows.Forms.Button btn_Start;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.Button button1;
    }
}

