using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;
using KeyenceSocket;
using ProjectionMappingApp;

namespace ResultMap
{

    public partial class FormResultMap : Form
    {
        // Win32 API を使ってウィンドウ移動を実現
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        // カスタムタイトルバーのパーツ
        //private Panel panelTitleBar;
        //private Button btnMinimize;
        //private Button btnMaximize;
        //private Button btnClose;

        //7/1　色変更に必要
        private bool ChangeColor = false; // デフォルトで描画する（returnしない）


        /// 設定ファイル名
        /// </summary>
        private string ConfigFile = "";

        CKeyenceSocket Plc = new CKeyenceSocket();

        /// <summary>
        /// システム設定パラメータ
        /// </summary>

        ResultMapConfig Config = new ResultMapConfig();

        public ResultMapData Data = new ResultMapData();

        #region 世界座標からプロジェクタ座標への変換

        // NOTE 2025/07/03 YAMADA
        // 世界座標でマップを作り、それをプロジェクタ座標に変換して投影する
        // 世界座標は軸座標から生成される。
        // 軸原点を(0,0)として、投影場所として軸座標(X0,Y0)（単位mm)にステージ移動
        // このときの世界座標は（格子座標＋軸座標）で得られる
        //
        // 世界座標の3点以上と、それに投影するプロジェクタの各点の座標から
        // アフィン変換を取得し記憶しておく。
        // 表示する際は、投影したい場所の世界座標にアフィン変換を適用し、プロジェクタ座標を取得し、
        // プロジェクタを用いて投影する。

        /// <summary>
        /// 世界座標からプロジェクタ座標へのアフィン変換
        /// </summary>
        private HTuple MatWorldToProjector;

        /// <summary>
        /// 世界座標からプロジェクタ座標への変換の準備
        /// </summary>
        /// <param name="ptWorld"></param>
        /// <param name="ptProjector"></param>
        public void PrepareMatWorldToProjector(Point[] ptWorld, Point[] ptProjector)
        {
            MatWorldToProjector = new HTuple();

            // 座標の数は同数である必要がある
            if (ptWorld.Length != ptProjector.Length) return;

            HTuple rows = new HTuple();
            HTuple columns = new HTuple();
            HTuple rowsTarget = new HTuple();
            HTuple columnsTarget = new HTuple();

            for (int i = 0; i < ptWorld.Length; i++)
            {
                rows[i] = ptWorld[i].Y;
                columns[i] = ptWorld[i].X;
                rowsTarget[i] = ptProjector[i].Y;
                columnsTarget[i] = ptProjector[i].X;
            }

            HOperatorSet.VectorToHomMat2d(rows, columns, rowsTarget, columnsTarget, out MatWorldToProjector);

        }

        /// <summary>
        /// 世界座標からプロジェクタ座標への変換
        /// </summary>
        /// <param name="ptWorld"></param>
        /// <param name="ptProjector"></param>
        public void ConvertWorldToProjector(Point ptWorld, out Point ptProjector)
        {
            ptProjector = new Point();

            HTuple rowProjector = new HTuple();
            HTuple columnProjector = new HTuple();
            HOperatorSet.AffineTransPoint2d(MatWorldToProjector, ptWorld.Y, ptWorld.X, out rowProjector, out columnProjector);

            ptProjector.Y = rowProjector;
            ptProjector.X = columnProjector;
        }

        #endregion

        FormMonitorMap frmMonitorMap;

        public FormResultMap()
        {


            InitializeComponent();

            // 6/6　Ptp 実装
            //this.MouseDown += Ptp_MouseDown;
            //this.MouseMove += Ptp_MouseMove;
            //this.MouseUp += Ptp_MouseUp;
            //this.Paint += Ptp_Paint;
            this.Paint += FormResultMap_Paint;
            // 6/6　Ptp 実装終わり


            //// カスタムタイトルバー用のパネル（※デザイナで作成していない場合）
            //Panel panelTitleBar = new Panel();
            //panelTitleBar.Name = "panelTitleBar";
            //panelTitleBar.Dock = DockStyle.Top;
            //panelTitleBar.MouseDown += PanelTitleBar_MouseDown;
            //this.Controls.Add(panelTitleBar);

            // 標準のタイトルバーを非表示に
            this.FormBorderStyle = FormBorderStyle.None;

  


            // Paintイベントに Switching_Paint_Status をバインド（登録）
            this.Paint += Switching_Paint_Status;

            // 右クリックで元の投影時に必要
            this.MouseUp += FormResultMap_MouseUp;

            try
            {
                // システム設定ファイル(XML)の読込み
                // モジュール名と同名のXMLファイルがあればそれを読み込む
                // なければ"system1.xml"を読み込む
                string moduleName = "";

                // 実行ファイルのフォルダを取得する
                Assembly mainAssembly = Assembly.GetExecutingAssembly();
                Module mainMod = mainAssembly.GetModules()[0];
                moduleName = mainMod.FullyQualifiedName;

                string path = Path.GetDirectoryName(moduleName);
                string fname = Path.GetFileNameWithoutExtension(moduleName);
                ConfigFile = path + "\\" + fname + ".xml";

                //XmlSerializerオブジェクトの作成
                System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(typeof(ResultMapConfig));

                //ファイルを開く
                System.IO.FileStream fs = new System.IO.FileStream(ConfigFile, System.IO.FileMode.Open);

                //XMLファイルから読み込み、逆シリアル化する
                try
                {
                    Config = (ResultMapConfig)serializer.Deserialize(fs);
                }
                catch (System.Exception)
                {

                }
                finally
                {
                    fs.Close();
                }

            }
            catch (System.Exception) { };

            GenerateRandomMap(ref Data);

            try
            {
                Screen[] allScreens = Screen.AllScreens;

                // スクリーンが2画面以上ならば最後のウィンドウへ
                if (allScreens.Length > 1)
                {
                    Screen s = allScreens[allScreens.Length - 1];
                    this.StartPosition = FormStartPosition.Manual;
                    this.Location = s.Bounds.Location;
                }
            }
            catch (System.Exception) { };

            // 
            frmMonitorMap = new FormMonitorMap();
            frmMonitorMap.frmMain = this;
            frmMonitorMap.Show();
        }
        #region タイトルバーの自作
        //　標準のタイトルバーだと全画面黒くならないので自作した
        //private void InitializeCustomTitleBar()
        //{
        //    // タイトルバーの Panel
        //    panelTitleBar = new Panel();
        //    panelTitleBar.Dock = DockStyle.Top;
        //    panelTitleBar.Height = 30;
        //    panelTitleBar.BackColor = Color.DimGray;
        //    panelTitleBar.MouseDown += PanelTitleBar_MouseDown;
        //    this.Controls.Add(panelTitleBar);

        //    // 閉じるボタン
        //    btnClose = new Button();
        //    btnClose.Text = "✕";
        //    btnClose.ForeColor = Color.White;
        //    btnClose.BackColor = Color.DarkRed;
        //    btnClose.FlatStyle = FlatStyle.Flat;
        //    btnClose.FlatAppearance.BorderSize = 0;
        //    btnClose.Size = new Size(40, 30);
        //    btnClose.Location = new Point(this.Width - 40, 0);
        //    btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        //    btnClose.Click += (s, e) => this.Close();
        //    panelTitleBar.Controls.Add(btnClose);

        //    // 最大化／復元ボタン
        //    btnMaximize = new Button();
        //    btnMaximize.Text = "⬜";
        //    btnMaximize.ForeColor = Color.White;
        //    btnMaximize.BackColor = Color.Gray;
        //    btnMaximize.FlatStyle = FlatStyle.Flat;
        //    btnMaximize.FlatAppearance.BorderSize = 0;
        //    btnMaximize.Size = new Size(40, 30);
        //    btnMaximize.Location = new Point(this.Width - 80, 0);
        //    btnMaximize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        //    btnMaximize.Click += BtnMaximize_Click;
        //    panelTitleBar.Controls.Add(btnMaximize);

        //    // 最小化ボタン
        //    btnMinimize = new Button();
        //    btnMinimize.Text = "―";
        //    btnMinimize.ForeColor = Color.White;
        //    btnMinimize.BackColor = Color.Gray;
        //    btnMinimize.FlatStyle = FlatStyle.Flat;
        //    btnMinimize.FlatAppearance.BorderSize = 0;
        //    btnMinimize.Size = new Size(40, 30);
        //    btnMinimize.Location = new Point(this.Width - 120, 0);
        //    btnMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        //    btnMinimize.Click += (s, e) => this.WindowState = FormWindowState.Minimized;
        //    panelTitleBar.Controls.Add(btnMinimize);
        //}

        // マウスで移動する処理
        private void PanelTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        // 最大化／復元の切り替え
        //private void BtnMaximize_Click(object sender, EventArgs e)
        //{
        //    if (this.WindowState == FormWindowState.Normal)
        //    {
        //        this.WindowState = FormWindowState.Maximized;
        //        btnMaximize.Text = "🗗"; // 復元アイコンに
        //    }
        //    else
        //    {
        //        this.WindowState = FormWindowState.Normal;
        //        btnMaximize.Text = "⬜"; // 最大化アイコンに
        //    }
        //}
        //　タイトルバー　自作終わり
        #endregion

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormResultMap_Load(object sender, EventArgs e)
        {
            // 接続中画面の表示
            FormSplash splash = new FormSplash();
            splash.StartPosition = FormStartPosition.CenterScreen;
            splash.Message = Config.Server + " に接続中…";
            splash.Show();
            splash.Refresh();

            // PLCの接続
            try
            {
                Plc.Open(Config.Server, Config.PortNo);

            }
            catch (System.Net.Sockets.SocketException)
            {
                Plc = null;
                MessageBox.Show(Config.Server + "に接続できませんでした");
            }

            // I/O監視スレッドの起動
            if (Plc != null)
            {
                Thread t = new Thread(new ThreadStart(ThreadProc));
                t.Start(); // スレッド実行 
            }

            // 起動画面のクローズ
            splash.Hide();
        }

        /// <summary>
        /// PLCから表示データを読み込む
        /// </summary>
        /// <param name="data"></param>
        public void ReadData(out ResultMapData data)
        {
            data = new ResultMapData();

            if (Plc.Client != null)
            {
                ushort[] words = null;

                // 結果情報の先頭
                int DmDataInfo = Config.DmData + 100;

                // 0から10ワード読み取る
                Plc.ReadD(DmDataInfo, 10, out words);
                data.XAdjust_mm = (double)(int)(words[1] << 16 | words[0]);     // 投影位置補正量X
                data.YAdjust_mm = (double)(int)(words[3] << 16 | words[2]);
                data.InfoType = (int)(words[5] << 16 | words[4]);               // 結果情報種類

                if (data.InfoType == 0)
                {

                }
                else if (data.InfoType == 1)
                {
                    // 1:格子

                    // 10から10ワード読み取る
                    Plc.ReadD(DmDataInfo + 10, 10, out words);

                    data.XNum = (int)(words[1] << 16 | words[0]);       // X個数
                    data.YNum = (int)(words[3] << 16 | words[2]);
                    data.XPitch_mm = (int)(words[5] << 16 | words[4]);
                    data.YPitch_mm = (int)(words[7] << 16 | words[6]);
                    data.Direction= (int)(words[9] << 16 | words[8]);

                    if (data.XNum * data.YNum > 0)
                    {
                        // 20から格子座標分
                        Plc.ReadD(DmDataInfo + 20, data.XNum * data.YNum, out words);

                        data.ResultArray = new int[data.XNum, data.YNum];

                        if (data.Direction == 0)
                        {
                            int index = 0;
                            for (int y = 0; y < data.ResultArray.GetLength(1); y++)
                            {
                                for (int x = 0; x < data.ResultArray.GetLength(0); x++)
                                {
                                    data.ResultArray[x, y] = words[index];
                                    index++;
                                }
                            }
                        }
                        else
                        {
                            int index = 0;
                            for (int x = 0; x < data.ResultArray.GetLength(0); x++)
                            {
                                for (int y = 0; y < data.ResultArray.GetLength(1); y++)
                                {
                                    data.ResultArray[x, y] = words[index];
                                    index++;
                                }
                            }
                        }
                    }
                }


            }
        }

        /// <summary>
        /// PLC通信スレッド
        /// </summary>
        private void ThreadProc()
        {
            UInt32 input32_prev = 0; // 32bit分入力
            //
            UInt32 output32_prev = 0;　// 32bit分出力
            Plc.Input32(Config.InputChannel, out output32_prev);

            while (true)
            {
                if (!Plc.Client.Connected) break;

                UInt32 input32 = 0;
                Plc.Input32(Config.InputChannel, out input32);

                UInt32 trigger = (UInt32)0x0001 << Config.DiTrigger;
                UInt32 ack = (UInt32)0x0001 << Config.DoAck;

                if ((input32 & trigger) != 0)
                {
                    if ((input32_prev & trigger) != 0)　//PLCの信号を読み取り
                    {
                        // PLCから表示情報を読み取る
                        ReadData(out Data);

                        // プロジェクタ側：マップの再表示
                        Invalidate();

                        // モニタ側：マップの再表示
                        frmMonitorMap.Invalidate();

                        // ACK＝ON
                        output32_prev |= ack;
                    }
                }
                else
                {
                    // ACK=OFF　ACK信号をOFF（0）に戻す（リセットする）
                    output32_prev &= (~ack);
                }

                // 個別結果の読取
                UInt32 diResult = (UInt32)0x0001 << Config.DiResult;
                UInt32 doResultAck = (UInt32)0x0001 << Config.DoResultAck;

                if ((input32 & diResult) != 0)
                {
                    if ((input32_prev & diResult) != 0)　//PLCの信号を読み取り
                    {
                        // 0から10ワード読み取る
                        ushort[] words = new ushort[10];
                        Plc.ReadD(Config.DmData, 10, out words);
                        int xIndex = (int)(words[1] << 16 | words[0]);      // X
                        int yIndex = (int)(words[3] << 16 | words[2]);      // Y
                        int res= (int)(words[5] << 16 | words[4]);          // 結果

                        // 結果領域の書き換え
                        if ((xIndex >= 0 && xIndex < Data.ResultArray.GetUpperBound(0)) &&
                            (yIndex >= 0 && yIndex < Data.ResultArray.GetUpperBound(0)) &&
                            (res >= 0 && res < 3))
                        {
                            Data.ResultArray[xIndex, yIndex] = res;
                        }
 

                        // プロジェクタ側：マップの再表示
                        Invalidate();

                        // モニタ側：マップの再表示
                        frmMonitorMap.Invalidate();

                        // ACK＝ON
                        output32_prev |= doResultAck;
                    }
                }
                else
                {
                    // ACK=OFF　ACK信号をOFF（0）に戻す（リセットする）
                    output32_prev &= (~doResultAck);
                }

                // このサイクルの出力
                Plc.Output32(Config.OutputChannel, output32_prev);

                input32_prev = input32;

                System.Threading.Thread.Sleep(100);
            }
        }

        /// <summary>
        /// ランダムに結果を生成する
        /// </summary>
        private void GenerateRandomMap(ref ResultMapData data)
        {
            data.ResultArray = new int[data.XNum, data.YNum];

            // 結果配列を仮生成
            Random rnd = new Random();      // Randomオブジェクトを作成
            for (int j = 0; j < data.ResultArray.GetLength(1); j++)
            {
                for (int i = 0; i < data.ResultArray.GetLength(0); i++)
                {
                    data.ResultArray[i, j] = rnd.Next(0, 3); // 0,1,2
                }
            }
        }

        /// <summary>
        /// すべての結果をNGとする
        /// </summary>
        /// <param name="data"></param>
        private void GenerateAllNgMap(ref ResultMapData data)
        {
            data.ResultArray = new int[data.XNum, data.YNum];

            // 結果配列を仮生成
            Random rnd = new Random();      // Randomオブジェクトを作成
            for (int j = 0; j < data.ResultArray.GetLength(1); j++)
            {
                for (int i = 0; i < data.ResultArray.GetLength(0); i++)
                {
                    data.ResultArray[i, j] = 2; // 0,1,2
                }
            }
        }

        /// <summary>
        /// マップの描画
        /// </summary>
        /// <param name="g"></param>
        /// <param name="data"></param>
        /// <param name="ngColor"></param>
        private void DrawResultTiles(Graphics g, ResultMapData data)
        {
            Color colorNG = Color.FromArgb(Config.ColorNG_A, Config.ColorNG_R, Config.ColorNG_G, Config.ColorNG_B);

            using (Pen penNone = new Pen(Color.Gray))
            using (SolidBrush brushOK = new SolidBrush(Color.White))
            using (SolidBrush brushNG = new SolidBrush(colorNG))
            {
                int x_num = data.ResultArray.GetLength(0);
                int y_num = data.ResultArray.GetLength(1);

                for (int y = 0; y < y_num; y++)
                {
                    for (int x = 0; x < x_num; x++)
                    {
                        // mm単位の座標情報
                        double xx_mm = x * data.XPitch_mm - (x_num * data.XPitch_mm) / 2 + data.XAdjust_mm;
                        double yy_mm = y * data.YPitch_mm - (y_num * data.YPitch_mm) / 2 + data.XAdjust_mm;
                        //int xx = x * Config.X_pitch - (x_num * Config.X_pitch) / 2 + Config.X_center;
                        //int yy = y * Config.Y_pitch - (y_num * Config.Y_pitch) / 2 + Config.Y_center;

                        // スクリーン座標中心基準に変換
                        int xx_pix = (int)((xx_mm + Config.TranslateX_mm) * Config.PixPerMm) + this.Width / 2;
                        int yy_pix = (int)((yy_mm + Config.TranslateY_mm) * Config.PixPerMm) + this.Height / 2;

                        Rectangle rect = new Rectangle(
                            xx_pix - Config.MarkWidth / 2,
                            yy_pix - Config.MarkHeight / 2,
                            Config.MarkWidth,
                            Config.MarkHeight
                        );

                        Brush brushToUse = null;
                        bool shouldDrawFill = false;
                        bool shouldDrawBorder = false;

                        switch (data.ResultArray[x, y])
                        {
                            case 2: // NG
                                brushToUse = brushNG;
                                shouldDrawFill = true;
                                break;

                            case 1: // OK
                                if (Config.DisplayOK)
                                {
                                    brushToUse = brushOK;
                                    shouldDrawFill = true;
                                }
                                break;

                            default: // 未検査
                                if (Config.DisplayNone)
                                {
                                    shouldDrawBorder = true;
                                }
                                break;
                        }

                        if (shouldDrawFill && brushToUse != null)
                        {
                            g.FillRectangle(brushToUse, rect);
                        }
                        else if (shouldDrawBorder)
                        {
                            g.DrawRectangle(penNone, rect);
                        }
                    }
                }
            }
        }
        // FromResultMapの簡素化
        private void FormResultMap_Paint(object sender, PaintEventArgs e)
        {
             DrawResultTiles(e.Graphics, Data);  // 共通描画処理
        }

        //UnifiedPaintの簡素化
        private void Switching_Paint_Status(object sender, PaintEventArgs e)
        {
            if (ChangeColor) return;

            //if (isPtpMode)
            //{
            //    if (dragStart != Point.Empty && dragEnd != Point.Empty)
            //    {
            //        var rect = PtpGetNormalizedRectangle(dragStart, dragEnd);
            //        using (var pen = new Pen(Color.Red, 2))
            //        {
            //            e.Graphics.DrawRectangle(pen, rect);
            //        }

            //        PtpDefineTilesWithinRectangle(e.Graphics, rect);
            //    }
            //    return;
            //}

            //if (Config.X_center == 0) return;

            DrawResultTiles(e.Graphics, Data); // 共通描画処理を利用
        }






        private void btnMenu_Click(object sender, EventArgs e)
        {
            FormSetting frmSetting = new FormSetting();

            frmSetting.Config = Config;

            DialogResult res = frmSetting.ShowDialog();

            if (res == DialogResult.OK)
            {
                Config = frmSetting.Config;
            }

            // 結果マップの再構築
            GenerateRandomMap(ref Data);

            Invalidate();
            Update();

        }

        /// <summary>
        /// 設定画面を開く
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tsmiEdit_Click(object sender, EventArgs e)
        {
            FormSetting frmSetting = new FormSetting();

            frmSetting.Config = Config;
            frmSetting.Data = Data;
            frmSetting.frmMain = this;

            DialogResult res = frmSetting.ShowDialog();

            if (res == DialogResult.OK)
            {
                Config = frmSetting.Config;
                Data = frmSetting.Data;
            }

            // 結果マップの再構築
            GenerateRandomMap(ref Data);

            Invalidate();
            Update();
        }



        private void FormResultMap_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                contextMenuStrip1.Show(this, e.Location); // 右クリック位置にメニューを表示
            }
        }

        //　6/6　Ptp実装
        private void Ptp_Click(object sender, EventArgs e)
        {
            //startDefining = true;
        }


        // Ptp（ドラッグ操作で始点と終点を定義 PtpDefineTilesWithinRectangleまで）
        //private void Ptp_MouseDown(object sender, MouseEventArgs e) // debug 用
        //{
        //    if (e.Button == MouseButtons.Left)
        //    {
        //        dragStart = e.Location;
        //        isDragging = true;
        //        //isDragMode = true;
        //        //endPoint = e.Location;
        //        this.Invalidate(); // ← ここで再描画を要求
        //    }
        //}


        //private void Ptp_MouseMove(object sender, MouseEventArgs e)
        //{
        //    if (isDragging)
        //    {
        //        dragEnd = e.Location;

        //        this.Invalidate(); // 再描画
        //    }
        //}

        //private void Ptp_MouseUp(object sender, MouseEventArgs e)
        //{
        //    if (e.Button == MouseButtons.Left)
        //    {
        //        dragEnd = e.Location;
        //        isDragging = false;
        //        //isDragMode = false;

        //        // 正規化された矩形として保存
        //        savedSelectionRect = PtpGetNormalizedRectangle(dragStart, dragEnd);
        //        isPtpMode = true; // ← Ptpモードに切り替える！

        //        this.Invalidate();
        //    }
        //}


        //private void Ptp_Paint(object sender, PaintEventArgs e)
        //{
        //    var g = e.Graphics;

        //    if (dragStart != Point.Empty && dragEnd != Point.Empty)
        //    {
        //        var rect = PtpGetNormalizedRectangle(dragStart, dragEnd);
        //        using (var pen = new Pen(Color.Red, 2))
        //        {
        //            g.DrawRectangle(pen, rect);
        //        }

        //        PtpDefineTilesWithinRectangle(g, rect);
        //    }
        //}

        //ドラッグ操作で描いた矩形領域（四角形）の座標を正規化（左上基準に整形）するためのメソッド
        private Rectangle PtpGetNormalizedRectangle(Point p1, Point p2)
        {
            int x = Math.Min(p1.X, p2.X);  //左端のX座標を求める
            int y = Math.Min(p1.Y, p2.Y);  //上端のY座標を求める
            int width = Math.Abs(p1.X - p2.X);  //幅を正にする
            int height = Math.Abs(p1.Y - p2.Y);  //高さも同様に絶対値
            return new Rectangle(x, y, width, height);  //正規化された四角形を返す
        }

        // 6/10 ピッチとタイルの大きさ参照
        private void PtpDefineTilesWithinRectangle(Graphics g, Rectangle rect)
        {
            //int pitchX = Config.X_pitch;
            //int pitchY = Config.Y_pitch;

            //int tileWidth = Config.MarkWidth;
            //int tileHeight = Config.MarkHeight;

            //for (int y = rect.Top; y < rect.Bottom; y += pitchY)
            //{
            //    for (int x = rect.Left; x < rect.Right; x += pitchX)
            //    {
            //        var tileRect = new Rectangle(x, y, tileWidth, tileHeight);
            //        g.FillRectangle(Brushes.LightBlue, tileRect);
            //        g.DrawRectangle(Pens.Black, tileRect);
            //    }
            //}
        }

        // 6/5 　全マス投影の実装
        private void tsmiFullmap_Click(object sender, EventArgs e)
        {
            if (Data.ResultArray == null) return;

            ////// 全マスに「OK（1）」を設定
            ////for (int j = 0; j < Data.ResultArray.GetLength(1); j++)
            ////{
            ////    for (int i = 0; i < Data.ResultArray.GetLength(0); i++)
            ////    {
            ////        Data.ResultArray[i, j] = 1; // 1=OK, 2=NG, 0=未検査（任意で変更可能）
            ////    }
            ////}
            // すべてNGとする
            GenerateAllNgMap(ref Data);

            //  全マス投影を描画するかの判定でOK表示も有効にするかどうか（NGと同じ色で出力するかどうか）
            Config.DisplayOK = true;


            // 再描画
            Invalidate();
            Update();
        }
        //　6/5　追記終わり


        // 6/19 右クリック時に「投影結果を元に戻す」を選択
        ////private void tsmiReturnResult_Click(object sender, EventArgs e)
        ////{
        ////    isPtpMode = false;
        ////    dragStart = Point.Empty;
        ////    dragEnd = Point.Empty;
        ////    savedSelectionRect = Rectangle.Empty;

        ////    this.Invalidate(); // 再描画
        ////}


        //// 中心座標の描画のクリックイベント
        //private void tsmiShowCenter_Click(object sender, EventArgs e)
        //{
        //    isShowingCenterCross = true;
        //    Invalidate(); // 再描画トリガ
        //}

        //private void ShowCenter_Paint(object sender, PaintEventArgs e)
        //{
        //    Graphics g = e.Graphics;
        //    g.SmoothingMode = SmoothingMode.AntiAlias;

        //    if (isShowingCenterCross)
        //    {
        //        // 背景を黒で塗りつぶし
        //        g.Clear(Color.Black);

        //        int centerX = this.ClientSize.Width / 2;
        //        int centerY = this.ClientSize.Height / 2;

        //        // 中心に十字線を描く
        //        Pen pen = new Pen(Color.Red, 2);
        //        g.DrawLine(pen, centerX - 20, centerY, centerX + 20, centerY); // 横線
        //        g.DrawLine(pen, centerX, centerY - 20, centerX, centerY + 20); // 縦線

        //        // 同心円を描く
        //        for (int r = 30; r <= 90; r += 30)
        //        {
        //            g.DrawEllipse(pen, centerX - r, centerY - r, r * 2, r * 2);
        //        }

        //        pen.Dispose();
        //    }
        //    else
        //    {
        //        // 通常の描画（ここに他の描画ロジック）
        //        g.Clear(Color.Black); // とりあえず黒背景のまま
        //    }
        //}


        //　6/30 タイルの色変更をする
        private void tsmiChangeColorTiles_Click(object sender, EventArgs e)
        {
            using (ColorDialog dlg = new ColorDialog())
            {
                Color colorNG = Color.FromArgb(Config.ColorNG_A, Config.ColorNG_R, Config.ColorNG_G, Config.ColorNG_B);


                dlg.Color = colorNG; // 現在の色を初期値として設定

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    colorNG = dlg.Color; // 選択した色を保存
                    //
                    Config.ColorNG_A = colorNG.A;
                    Config.ColorNG_R = colorNG.R;
                    Config.ColorNG_G = colorNG.G;
                    Config.ColorNG_B = colorNG.B;


                    this.Invalidate();   // 再描画
                    this.Update();
                }
            }
        }

        // 7/18 投影サイズの調整　

        //private void tsmiAdjustMapping_Click(object sender, EventArgs e)
        //{
        //    var form = new FormSizeAdjustMapping();  // コピーしてきたフォーム
        //    form.Show();             // または ShowDialog() でモーダル表示

        //}

        private void tsmiExit_Click(object sender, EventArgs e)
        {
            if (Plc != null) Plc.close();

            this.Close();
        }

        private void FormResultMap_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Plc != null) Plc.close();


            //XmlSerializerオブジェクトを作成
            //書き込むオブジェクトの型を指定する
            System.Xml.Serialization.XmlSerializer serializer =
                new System.Xml.Serialization.XmlSerializer(typeof(ResultMapConfig));

            // XMLの文字コードをUNICODEにするためにFileStreamからStreamWriterに変更
            StreamWriter sw = new StreamWriter(ConfigFile, false, Encoding.UTF8);

            serializer.Serialize(sw, Config);

            sw.Close();
        }

        private void tsmiPtp_Click(object sender, EventArgs e)
        {

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void tsmiAdjustMapping_Click_1(object sender, EventArgs e)
        {

        }

        private void tsmShowTitleBar_Click(object sender, EventArgs e)
        {
            if (FormBorderStyle == FormBorderStyle.None)
            {
                FormBorderStyle = FormBorderStyle.Sizable;
            }
            else
            {
                this.FormBorderStyle = FormBorderStyle.None; // 枠・ツールバーを消す
                this.WindowState = FormWindowState.Maximized; // 最大化
                this.TopMost = true;                          // 常に最前面に
                this.Bounds = Screen.PrimaryScreen.Bounds;    // プライマリ画面全体にフィット


            }

        }
    }

    public class ResultMapConfig
    {
        public int ColorNG_A = 0;
        public int ColorNG_R = 0;
        public int ColorNG_G = 0;
        public int ColorNG_B = 0;

        /// <summary>
        /// 欠陥表示色
        /// </summary>
        //private Color ColorNG = Color.SkyBlue; // 初期値をSkyBlueに 

        /// <summary>
        /// OKをマーキングする
        /// </summary>
        public bool DisplayOK = false;

        /// <summary>
        /// 未検査をマーキングする
        /// </summary>
        public bool DisplayNone = false;

        //public int X_center = 0;
        //public int Y_center = 0;

        /// <summary>
        /// mmからスクリーン座標への変換
        /// </summary>
        public double TranslateX_mm = 0.0;
        public double TranslateY_mm = 0.0;
        public double PixPerMm = 1.0;

        /// <summary>
        /// マークのピッチ
        /// </summary>
        //public int X_pitch = 60;
        //public int Y_pitch = 60;

        /// <summary>
        /// マークのサイズ
        /// </summary>
        public int MarkWidth = 50;
        public int MarkHeight = 50;

        /// <summary>
        /// KVのIPアドレス
        /// </summary>
        public string Server = "192.168.0.10";

        /// <summary>
        /// KVのポート番号
        /// </summary>
        public int PortNo = 8501;

        /// <summary>
        /// 入力リレーの先頭アドレス
        /// </summary>
        public int InputChannel = 1000;

        /// <summary>
        /// 出力リレーの先頭アドレス
        /// </summary>
        public int OutputChannel = 2000;

        // 更新トリガ
        public int DiTrigger = 0;
        public int DiProjON = 1;
        public int DiResult = 2;
        public int DiMoveReady = 3;

        // 更新トリガACK
        public int DoAck = 0;
        public int DoResultAck = 1;
        public int DoMove = 2;

        // DM割付
        // +0:個片結果X
        // +2:個片結果Y
        // +4:個片結果OK/NG
        // +10:移動指示X
        // +12:移動指示Y
        // +100;投影位置補正量X
        // +102:投影位置補正量Y
        // +104:欠陥情報種類
        // +110:X個数
        // +112:Y個数
        // +114:Xピッチ
        // +116:Yピッチ
        // +118:判定情報方向
        // +120:判定情報
        public int DmData = 100;

    }

    public class ResultMapData
    {
        public double XAdjust_mm = 0;
        public double YAdjust_mm = 0;
        public int InfoType = 1;
        public int XNum = 5;
        public int YNum = 5;
        public double XPitch_mm = 10;
        public double YPitch_mm = 10;
        public int Direction = 0;

        // 結果領域
        public int[,] ResultArray = null;
    }
}

