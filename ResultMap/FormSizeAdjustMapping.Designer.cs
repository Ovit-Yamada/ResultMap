namespace ProjectionMappingApp
{
    partial class FormSizeAdjustMapping
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtWidth;
        private System.Windows.Forms.TextBox txtHeight;
        private System.Windows.Forms.TextBox txtOffsetX;
        private System.Windows.Forms.TextBox txtOffsetY;
        private System.Windows.Forms.Button btnDraw;
        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.CheckBox chkMarkers;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtWidth = new System.Windows.Forms.TextBox();
            txtHeight = new System.Windows.Forms.TextBox();
            txtOffsetX = new System.Windows.Forms.TextBox();
            txtOffsetY = new System.Windows.Forms.TextBox();
            btnDraw = new System.Windows.Forms.Button();
            pictureBox = new System.Windows.Forms.PictureBox();
            chkMarkers = new System.Windows.Forms.CheckBox();
            chkCentering = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            SuspendLayout();
            // 
            // txtWidth
            // 
            txtWidth.Location = new System.Drawing.Point(12, 12);
            txtWidth.Name = "txtWidth";
            txtWidth.Size = new System.Drawing.Size(60, 27);
            txtWidth.TabIndex = 0;
            txtWidth.Text = "10";
            // 
            // txtHeight
            // 
            txtHeight.Location = new System.Drawing.Point(78, 12);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new System.Drawing.Size(60, 27);
            txtHeight.TabIndex = 1;
            txtHeight.Text = "10";
            // 
            // txtOffsetX
            // 
            txtOffsetX.Location = new System.Drawing.Point(144, 12);
            txtOffsetX.Name = "txtOffsetX";
            txtOffsetX.Size = new System.Drawing.Size(60, 27);
            txtOffsetX.TabIndex = 2;
            txtOffsetX.Text = "0";
            // 
            // txtOffsetY
            // 
            txtOffsetY.Location = new System.Drawing.Point(210, 12);
            txtOffsetY.Name = "txtOffsetY";
            txtOffsetY.Size = new System.Drawing.Size(60, 27);
            txtOffsetY.TabIndex = 3;
            txtOffsetY.Text = "0";
            // 
            // btnDraw
            // 
            btnDraw.Location = new System.Drawing.Point(636, 9);
            btnDraw.Name = "btnDraw";
            btnDraw.Size = new System.Drawing.Size(75, 23);
            btnDraw.TabIndex = 4;
            btnDraw.Text = "描画";
            btnDraw.UseVisualStyleBackColor = true;
            btnDraw.Click += btnDraw_Click;
            // 
            // pictureBox
            // 
            pictureBox.BackColor = System.Drawing.Color.Black;
            pictureBox.Location = new System.Drawing.Point(12, 40);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new System.Drawing.Size(1024, 768);
            pictureBox.TabIndex = 6;
            pictureBox.TabStop = false;
            pictureBox.Paint += pictureBox_Paint;
            // 
            // chkMarkers
            // 
            chkMarkers.AutoSize = true;
            chkMarkers.Checked = true;
            chkMarkers.CheckState = System.Windows.Forms.CheckState.Checked;
            chkMarkers.Location = new System.Drawing.Point(730, 9);
            chkMarkers.Name = "chkMarkers";
            chkMarkers.Size = new System.Drawing.Size(103, 24);
            chkMarkers.TabIndex = 5;
            chkMarkers.Text = "基準マーカー";
            chkMarkers.UseVisualStyleBackColor = true;
            // 
            // chkCentering
            // 
            chkCentering.AutoSize = true;
            chkCentering.Location = new System.Drawing.Point(497, 10);
            chkCentering.Name = "chkCentering";
            chkCentering.Size = new System.Drawing.Size(88, 24);
            chkCentering.TabIndex = 9;
            chkCentering.Text = "中央揃え";
            chkCentering.UseVisualStyleBackColor = true;
            // 
            // SizeAdjustMapping
            // 
            ClientSize = new System.Drawing.Size(1050, 820);
            Controls.Add(chkCentering);
            Controls.Add(pictureBox);
            Controls.Add(chkMarkers);
            Controls.Add(btnDraw);
            Controls.Add(txtOffsetY);
            Controls.Add(txtOffsetX);
            Controls.Add(txtHeight);
            Controls.Add(txtWidth);
            Name = "SizeAdjustMapping";
            Text = "プロジェクションマッピング設定";
            Load += SizeAdjustMapping_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.CheckBox chkCentering;
    }
}