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
    public partial class FormSetting : Form
    {
        public FormResultMap frmMain;

        /// <summary>
        /// 設定対象パラメータ
        /// </summary>
        public ResultMapConfig Config = new ResultMapConfig();

        public ResultMapData Data = new ResultMapData();


        public FormSetting()
        {
            InitializeComponent();

            // 5/27 鯨井追記 標準のタイトルバーを表示させる設定（マウス操作可能にするための機能実装）
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.ControlBox = true;
            this.Text = "プロジェクションマッピング設定画面";
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            //　追記終わり
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            GetDlgData();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        /// <summary>
        /// 設定値を表示する
        /// </summary>
        private void SetDlgData()
        {
            tbMarkWidth.Text = Config.MarkWidth.ToString();
            tbMarkHeight.Text = Config.MarkHeight.ToString();
            cbDisplayOK.Checked = Config.DisplayOK;
            cbDisplayNone.Checked = Config.DisplayNone;

            // 通信関連
            tbIPAddress.Text = Config.Server;
            tbPort.Text = Config.PortNo.ToString();
            // 入力
            tbInputRelay.Text = Config.InputChannel.ToString();
            tbDiTrigger.Text = Config.DiTrigger.ToString();
            tbDiProjON.Text = Config.DiProjON.ToString();
            tbDiResult.Text = Config.DiResult.ToString();
            tbDiMoveReady.Text = Config.DiMoveReady.ToString();
            //
            // 出力
            tbOutputRelay.Text = Config.OutputChannel.ToString();
            tbDoAck.Text = Config.DoAck.ToString();
            tbDoResultAck.Text = Config.DoResultAck.ToString();
            tbDoMove.Text = Config.DoMove.ToString();
            //
            tbDmData.Text = Config.DmData.ToString();

            // 変換関連
            tbTranslateX.Text = Config.TranslateX_mm.ToString();
            tbTranslateY.Text = Config.TranslateY_mm.ToString();
            tbScale.Text = Config.PixPerMm.ToString();

            //if (double.TryParse(tbTranslateX.Text, out valueD)) Config.TranslateX_mm = valueD;
            //if (double.TryParse(tbTranslateY.Text, out valueD)) Config.TranslateY_mm = valueD;
            //if (double.TryParse(tbScale.Text, out valueD)) Config.PixPerMm = valueD;

            // 現在の表示情報
            tbXAdjust.Text = Data.XAdjust_mm.ToString();
            tbYAdjust.Text = Data.YAdjust_mm.ToString();
            rbInfoType0.Checked = (Data.InfoType == 0);
            rbInfoType1.Checked = (Data.InfoType == 1);
            tbXNum.Text = Data.XNum.ToString();
            tbYNum.Text = Data.YNum.ToString();
            tbXpitch.Text = Data.XPitch_mm.ToString();
            tbYpitch.Text = Data.YPitch_mm.ToString();

        }

        private void GetDlgData()
        {
            int value;
            double valueD;

            if (int.TryParse(tbMarkWidth.Text, out value)) Config.MarkWidth = value;
            if (int.TryParse(tbMarkHeight.Text, out value)) Config.MarkHeight = value;
            Config.DisplayOK = cbDisplayOK.Checked;
            Config.DisplayNone = cbDisplayNone.Checked;

            // 通信設定
            Config.Server = tbIPAddress.Text;
            if (int.TryParse(tbPort.Text, out value)) Config.PortNo = value;
            //
            if (int.TryParse(tbInputRelay.Text, out value)) Config.InputChannel = value;
            if (int.TryParse(tbDiTrigger.Text, out value)) Config.DiTrigger = value;
            if (int.TryParse(tbDiProjON.Text, out value)) Config.DiProjON = value;
            if (int.TryParse(tbDiResult.Text, out value)) Config.DiResult = value;
            if (int.TryParse(tbDiMoveReady.Text, out value)) Config.DiMoveReady = value;

            if (int.TryParse(tbOutputRelay.Text, out value)) Config.OutputChannel = value;
            if (int.TryParse(tbDoAck.Text, out value)) Config.DoAck = value;
            if (int.TryParse(tbDoResultAck.Text, out value)) Config.DoResultAck = value;
            if (int.TryParse(tbDoMove.Text, out value)) Config.DoMove = value;
            //
            if (int.TryParse(tbDmData.Text, out value)) Config.DmData = value;

            if (double.TryParse(tbTranslateX.Text, out valueD)) Config.TranslateX_mm = valueD;
            if (double.TryParse(tbTranslateY.Text, out valueD)) Config.TranslateY_mm = valueD;
            if (double.TryParse(tbScale.Text, out valueD)) Config.PixPerMm = valueD;

            // 現在値
            if (double.TryParse(tbXAdjust.Text, out valueD)) Data.XAdjust_mm = valueD;
            if(double.TryParse(tbYAdjust.Text, out valueD)) Data.YAdjust_mm = valueD;
            if (rbInfoType0.Checked) Data.InfoType = 0;
            if (rbInfoType0.Checked) Data.InfoType = 0;
            if (int.TryParse(tbXNum.Text, out value)) Data.XNum = value;
            if (int.TryParse(tbYNum.Text, out value)) Data.YNum = value;
            if (double.TryParse(tbXpitch.Text, out valueD)) Data.XPitch_mm = valueD;
            if(double.TryParse(tbYpitch.Text, out valueD)) Data.YPitch_mm = valueD;

        }

        private void FormSetting_Load(object sender, EventArgs e)
        {
            SetDlgData();
        }

        private void label11_Click(object sender, EventArgs e)
        {
            //行タイトル
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //行の値
        }

        private void label12_Click(object sender, EventArgs e)
        {
            //列タイトル
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            //列の値
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void tbXpitch_TextChanged(object sender, EventArgs e)
        {
            // ピッチX方向
        }

        private void tbYpitch_TextChanged(object sender, EventArgs e)
        {
            //ピッチY方向
        }

        private void btnReadPlc_Click(object sender, EventArgs e)
        {
            // データをPLCから読み出す
            frmMain.ReadData(out Data);

            // 読みだした結果を表示する
            SetDlgData();

        }

        private void cbDisplayOK_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
