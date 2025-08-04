
namespace ResultMap
{
    partial class FormResultMap
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiFullmap = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiPtp = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiReturnResult = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiChangeColorTiles = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiExit = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmShowTitleBar = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiEdit,
            this.tsmiFullmap,
            this.tsmiPtp,
            this.tsmiReturnResult,
            this.tsmiChangeColorTiles,
            this.tsmShowTitleBar,
            this.toolStripSeparator1,
            this.tsmiExit});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(181, 186);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // tsmiEdit
            // 
            this.tsmiEdit.Name = "tsmiEdit";
            this.tsmiEdit.Size = new System.Drawing.Size(180, 22);
            this.tsmiEdit.Text = "設定";
            this.tsmiEdit.Click += new System.EventHandler(this.tsmiEdit_Click);
            // 
            // tsmiFullmap
            // 
            this.tsmiFullmap.Name = "tsmiFullmap";
            this.tsmiFullmap.Size = new System.Drawing.Size(180, 22);
            this.tsmiFullmap.Text = "全マス投影";
            this.tsmiFullmap.Click += new System.EventHandler(this.tsmiFullmap_Click);
            // 
            // tsmiPtp
            // 
            this.tsmiPtp.Name = "tsmiPtp";
            this.tsmiPtp.Size = new System.Drawing.Size(180, 22);
            this.tsmiPtp.Text = "始点と終点を定義";
            // 
            // tsmiReturnResult
            // 
            this.tsmiReturnResult.Name = "tsmiReturnResult";
            this.tsmiReturnResult.Size = new System.Drawing.Size(180, 22);
            this.tsmiReturnResult.Text = "元の検査結果に戻す";
            this.tsmiReturnResult.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            this.tsmiReturnResult.MouseUp += new System.Windows.Forms.MouseEventHandler(this.FormResultMap_MouseUp);
            // 
            // tsmiChangeColorTiles
            // 
            this.tsmiChangeColorTiles.Name = "tsmiChangeColorTiles";
            this.tsmiChangeColorTiles.Size = new System.Drawing.Size(180, 22);
            this.tsmiChangeColorTiles.Text = "タイルの色を変更";
            this.tsmiChangeColorTiles.Click += new System.EventHandler(this.tsmiChangeColorTiles_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(177, 6);
            // 
            // tsmiExit
            // 
            this.tsmiExit.Name = "tsmiExit";
            this.tsmiExit.Size = new System.Drawing.Size(180, 22);
            this.tsmiExit.Text = "終了";
            this.tsmiExit.Click += new System.EventHandler(this.tsmiExit_Click);
            // 
            // tsmShowTitleBar
            // 
            this.tsmShowTitleBar.Name = "tsmShowTitleBar";
            this.tsmShowTitleBar.Size = new System.Drawing.Size(180, 22);
            this.tsmShowTitleBar.Text = "タイトルバーを表示";
            this.tsmShowTitleBar.Click += new System.EventHandler(this.tsmShowTitleBar_Click);
            // 
            // FormResultMap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ContextMenuStrip = this.contextMenuStrip1;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormResultMap";
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormResultMap_FormClosing);
            this.Load += new System.EventHandler(this.FormResultMap_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.FormResultMap_Paint);
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tsmiEdit;
        private System.Windows.Forms.ToolStripMenuItem tsmiExit;
        private System.Windows.Forms.ToolStripMenuItem tsmiFullmap;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem tsmiPtp;
        private System.Windows.Forms.ToolStripMenuItem tsmiReturnResult;
        private System.Windows.Forms.ToolStripMenuItem tsmiChangeColorTiles;
        private System.Windows.Forms.ToolStripMenuItem tsmShowTitleBar;
        //private System.Windows.Forms.ToolStripMenuItem tsmiChangeColorTile;
    }
}

