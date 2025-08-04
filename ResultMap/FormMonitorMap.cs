using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ResultMap
{
    public partial class FormMonitorMap : Form
    {
        public FormResultMap frmMain = null;

        /// <summary>
        /// マークのピッチ
        /// </summary>
        int MarkPitch = 20;

        public FormMonitorMap()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 再描画イベント
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FormMonitorMap_Paint(object sender, PaintEventArgs e)
        {
            DrawResultTiles(e.Graphics, frmMain.Data);  // 共通描画処理
        }

        /// <summary>
        /// マップの描画
        /// </summary>
        /// <param name="g"></param>
        /// <param name="data"></param>
        /// <param name="ngColor"></param>
        private void DrawResultTiles(Graphics g, ResultMapData data)
        {
            using (Pen penNone = new Pen(Color.Gray))
            using (SolidBrush brushOK = new SolidBrush(Color.Green))
            using (SolidBrush brushNG = new SolidBrush(Color.Red))
            {
                int x_num = data.ResultArray.GetLength(0);
                int y_num = data.ResultArray.GetLength(1);


                int mark = MarkPitch - 2;

                for (int y = 0; y < y_num; y++)
                {
                    for (int x = 0; x < x_num; x++)
                    {
 
                        int xx = x * MarkPitch;
                        int yy = y * MarkPitch;

                        Rectangle rect = new Rectangle(
                            xx,
                            yy,
                            mark,
                            mark
                        );

                        switch (data.ResultArray[x, y])
                        {
                            case 2: // NG
                                g.FillRectangle(brushNG, rect);
                                break;
                            case 1: // OK
                                g.FillRectangle(brushOK, rect);
                                break;
                            default: // 未検査
                                g.DrawRectangle(penNone, rect);
                                break;
                        }

                    }
                }
            }
        }

        private void FormMonitorMap_Click(object sender, EventArgs e)
        {
  

        }

        private void FormMonitorMap_MouseClick(object sender, MouseEventArgs e)
        {
            int x = e.X;
            int y = e.Y;

            int xIndex = e.X / MarkPitch;
            int yindex = e.Y / MarkPitch;

            string mes = "(" + xIndex.ToString() + "," + yindex.ToString() + ")";
            MessageBox.Show(mes);
        }
    }
}
