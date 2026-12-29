namespace CurrencyConverterApplication
{
    partial class FavoritesForm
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
            this.lblFavoritesTitle = new System.Windows.Forms.Label();
            this.dgvFavorites = new System.Windows.Forms.DataGridView();
            this.colFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnUserFavorite = new System.Windows.Forms.Button();
            this.btnRemoveFavorite = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).BeginInit();
            this.SuspendLayout();
            // 
            // lblFavoritesTitle
            // 
            this.lblFavoritesTitle.AutoSize = true;
            this.lblFavoritesTitle.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFavoritesTitle.Location = new System.Drawing.Point(289, 25);
            this.lblFavoritesTitle.Name = "lblFavoritesTitle";
            this.lblFavoritesTitle.Size = new System.Drawing.Size(282, 36);
            this.lblFavoritesTitle.TabIndex = 0;
            this.lblFavoritesTitle.Text = "التحويلات المفضلة ";
            // 
            // dgvFavorites
            // 
            this.dgvFavorites.AllowUserToAddRows = false;
            this.dgvFavorites.AllowUserToDeleteRows = false;
            this.dgvFavorites.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFavorites.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFavorites.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFrom,
            this.colTo});
            this.dgvFavorites.Location = new System.Drawing.Point(25, 100);
            this.dgvFavorites.Name = "dgvFavorites";
            this.dgvFavorites.ReadOnly = true;
            this.dgvFavorites.RowHeadersWidth = 51;
            this.dgvFavorites.RowTemplate.Height = 26;
            this.dgvFavorites.Size = new System.Drawing.Size(749, 287);
            this.dgvFavorites.TabIndex = 1;
            this.dgvFavorites.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFavorites_CellContentClick);
            // 
            // colFrom
            // 
            this.colFrom.HeaderText = "من عملة";
            this.colFrom.MinimumWidth = 6;
            this.colFrom.Name = "colFrom";
            this.colFrom.ReadOnly = true;
            // 
            // colTo
            // 
            this.colTo.HeaderText = "إلي عملة";
            this.colTo.MinimumWidth = 6;
            this.colTo.Name = "colTo";
            this.colTo.ReadOnly = true;
            // 
            // btnUserFavorite
            // 
            this.btnUserFavorite.Location = new System.Drawing.Point(35, 404);
            this.btnUserFavorite.Name = "btnUserFavorite";
            this.btnUserFavorite.Size = new System.Drawing.Size(140, 40);
            this.btnUserFavorite.TabIndex = 2;
            this.btnUserFavorite.Text = "استخدام الزوج";
            this.btnUserFavorite.UseVisualStyleBackColor = true;
            this.btnUserFavorite.Click += new System.EventHandler(this.btnUserFavorite_Click);
            // 
            // btnRemoveFavorite
            // 
            this.btnRemoveFavorite.Location = new System.Drawing.Point(595, 404);
            this.btnRemoveFavorite.Name = "btnRemoveFavorite";
            this.btnRemoveFavorite.Size = new System.Drawing.Size(140, 40);
            this.btnRemoveFavorite.TabIndex = 3;
            this.btnRemoveFavorite.Text = "حذف المحدد";
            this.btnRemoveFavorite.UseVisualStyleBackColor = true;
            this.btnRemoveFavorite.Click += new System.EventHandler(this.btnRemoveFavorite_Click);
            // 
            // FavoritesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnRemoveFavorite);
            this.Controls.Add(this.btnUserFavorite);
            this.Controls.Add(this.dgvFavorites);
            this.Controls.Add(this.lblFavoritesTitle);
            this.Name = "FavoritesForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "التحويلات المفضلة";
            this.Load += new System.EventHandler(this.FavoritesForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFavoritesTitle;
        private System.Windows.Forms.DataGridView dgvFavorites;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTo;
        private System.Windows.Forms.Button btnUserFavorite;
        private System.Windows.Forms.Button btnRemoveFavorite;
    }
}