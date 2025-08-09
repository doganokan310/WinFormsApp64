namespace WinFormsApp64
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnShow = new Button();
            lstSonuc = new ListBox();
            btnAdd = new Button();
            btnTersEkle = new Button();
            btnWhile = new Button();
            btnDon = new Button();
            SuspendLayout();
            // 
            // btnShow
            // 
            btnShow.Location = new Point(12, 35);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(94, 29);
            btnShow.TabIndex = 0;
            btnShow.Text = "Show";
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // lstSonuc
            // 
            lstSonuc.FormattingEnabled = true;
            lstSonuc.Location = new Point(212, 12);
            lstSonuc.Name = "lstSonuc";
            lstSonuc.Size = new Size(218, 344);
            lstSonuc.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 140);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnTersEkle
            // 
            btnTersEkle.Location = new Point(12, 191);
            btnTersEkle.Name = "btnTersEkle";
            btnTersEkle.Size = new Size(94, 58);
            btnTersEkle.TabIndex = 3;
            btnTersEkle.Text = "Tersten  Ekle";
            btnTersEkle.UseVisualStyleBackColor = true;
            btnTersEkle.Click += btnTersEkle_Click;
            // 
            // btnWhile
            // 
            btnWhile.Location = new Point(12, 277);
            btnWhile.Name = "btnWhile";
            btnWhile.Size = new Size(94, 29);
            btnWhile.TabIndex = 4;
            btnWhile.Text = "While";
            btnWhile.UseVisualStyleBackColor = true;
            btnWhile.Click += btnWhile_Click;
            // 
            // btnDon
            // 
            btnDon.Location = new Point(12, 327);
            btnDon.Name = "btnDon";
            btnDon.Size = new Size(94, 29);
            btnDon.TabIndex = 5;
            btnDon.Text = "Dön";
            btnDon.UseVisualStyleBackColor = true;
            btnDon.Click += btnDon_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDon);
            Controls.Add(btnWhile);
            Controls.Add(btnTersEkle);
            Controls.Add(btnAdd);
            Controls.Add(lstSonuc);
            Controls.Add(btnShow);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnShow;
        private ListBox lstSonuc;
        private Button btnAdd;
        private Button btnTersEkle;
        private Button btnWhile;
        private Button btnDon;
    }
}
