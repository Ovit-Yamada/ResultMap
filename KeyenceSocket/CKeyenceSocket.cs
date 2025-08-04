using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

using System.Net.Sockets;
using System.Diagnostics;

namespace KeyenceSocket
{
	public class CKeyenceSocket
	{
		public TcpClient Client = null;
		private string conectedServer = "";
		private int connectedPort = 0;

		// ------------------------------------------------------------
		//  オープン
		// ------------------------------------------------------------
		public void Open(string server, int port)
		{
			try
			{
				// 接続されたポート
				conectedServer = server;
				connectedPort = port;

				// サーバーに接続
				Client = new TcpClient(server, port);

			}
			catch (System.Net.Sockets.SocketException except)
			{
				Client = null;
				throw (except);
			}
		}

		// ------------------------------------------------------------
		//  クローズ
		// ------------------------------------------------------------
		public void close()
		{
			try
			{
				lock (Client)
				{
					// クライアントをクローズする
					Client.Close();
				}
			}
			catch (Exception )
			{

			}
		}

		// ------------------------------------------------------------
		//  32点入力をUInt32で取得する
		//	  0:成功  / 0以外:失敗
		// ------------------------------------------------------------
		public UInt32 Input32(int device, out UInt32 ret32)
		{

			try
			{
				if (Client == null)
				{
					//client = new TcpClient(conectedServer, connectedPort);

                    ret32 = 0;
                    return 2;
				}


				// サーバーにメッセージ送信
				string command = "RD R" + device.ToString() + ".D" + "\r"; //10進32ビット符号なし

				Byte[] data = Encoding.GetEncoding(932).GetBytes(command);

				string msg = "";



				lock (Client)
				{
					//System.Diagnostics.fMain.CallTextMonitorWriteLine(command);

					NetworkStream stream = Client.GetStream();
					stream.Write(data, 0, data.Length);
					//Console.WriteLine("送信: {0}", message);

					Stopwatch sw = new Stopwatch();
					sw.Start();

					// 受信
                    byte[] recv = new byte[4096];
					int len;
					MemoryStream ms = new MemoryStream();

					//すべて受信する
					//(無限ループに陥る恐れあり)
					do
					{
						//受信
						len = stream.Read(recv, 0, recv.Length);
						ms.Write(recv, 0, len);

						//文字列に変換する
						msg = Encoding.UTF8.GetString(ms.ToArray());

						// タイムアウト処理
						//if (sw.ElapsedMilliseconds > timeOut) throw new TimeoutException();
					}
					while (stream.DataAvailable);

					ms.Close();

					sw.Stop();

					//fMain.CallTextMonitorWriteLine(command);
				}
				msg.Replace("\r\n", "");
				ret32 = Convert.ToUInt32(msg);
			}
			catch (Exception )
			{
				Client = null;
				//Console.WriteLine(ex.Message);
				ret32 = 0;
				return 2;
			}

			return 0;

		}

        /// <summary>
        /// 32点出力
        /// </summary>
        /// <param name="device">先頭のR番号</param>
        /// <param name="output32">32点出力値</param>
        /// <returns></returns>
		public UInt32 Output32(int device, UInt32 output32)
		{
			try
			{
				if (Client == null)
				{
					//client = new TcpClient(conectedServer, connectedPort);
                    return 0;
				}

				// サーバーにメッセージ送信
				string command = "WR R" + device.ToString() + ".D " + output32.ToString() + "\r"; //10進32ビット符号なし


				Byte[] data = System.Text.Encoding.GetEncoding(932).GetBytes(command);

				string msg = "";

				lock (Client)
				{
					//fMain.CallTextMonitorWriteLine(command);

					NetworkStream stream = Client.GetStream();
					stream.Write(data, 0, data.Length);

					Stopwatch sw = new Stopwatch();
					sw.Start();

                    byte[] recv = new byte[4096];
					int len;
					System.IO.MemoryStream ms = new System.IO.MemoryStream();

					//すべて受信する
					//(無限ループに陥る恐れあり)
					do
					{
						//受信
						len = stream.Read(recv, 0, recv.Length);
						ms.Write(recv, 0, len);

						//文字列に変換する
						msg = Encoding.UTF8.GetString(ms.ToArray());
					}
					while (stream.DataAvailable);

					ms.Close();

					//fMain.CallTextMonitorWriteLine(command);
				}

				string resCode = msg.Substring(0, 2);
				//fMain.CallTextMonitorWriteLine(resCode);

 
                //if (resCode == "E0") Console.WriteLine(" デバイス番号異常 ");
                //if (resCode == "E1") Console.WriteLine(" コマンド異常 ");
                //if (resCode == "E2") Console.WriteLine(" プログラム未登録 ");
                //if (resCode == "E4") Console.WriteLine(" 書き込み禁止 ");
                //if (resCode == "E5") Console.WriteLine(" 本体エラー ");
                //if (resCode == "E6") Console.WriteLine(" コメントなし ");

				if (resCode != "OK") return 3;

			}
			catch (Exception )
			{
				Client = null;
				//Console.WriteLine(ex.Message);
				return 2;
			}

			return 0;

		}

		// ------------------------------------------------------------
		//  1ビットを入力する
		//	  0:成功  / 0以外:失敗
		// ------------------------------------------------------------
		public UInt32 inputbit(int device, out bool Bit)
		{
			Bit = false;
			try
			{
				if (Client == null)
				{
					Client = new TcpClient(conectedServer, connectedPort);
				}

				// サーバーにメッセージ送信
				int outbit = Bit ? 1 : 0;
				string command = "RD R" + device.ToString() + "\r"; //ビット

				Byte[] data = System.Text.Encoding.GetEncoding(932).GetBytes(command);

				string msg = "";

				lock (Client)
				{
					NetworkStream stream = Client.GetStream();
					stream.Write(data, 0, data.Length);
					//    Console.WriteLine("{0}", command);

					Stopwatch sw = new Stopwatch();
					sw.Start();

                    byte[] recv = new byte[4096];
					int len;
					System.IO.MemoryStream ms = new System.IO.MemoryStream();

					//すべて受信する
					//(無限ループに陥る恐れあり)
					do
					{
						//受信
						len = stream.Read(recv, 0, recv.Length);
						ms.Write(recv, 0, len);

						//文字列に変換する
						msg = Encoding.UTF8.GetString(ms.ToArray());
					}
					while (stream.DataAvailable);

					ms.Close();
				}
				msg.Replace("\r\n", "");
				Bit = (msg.Substring(0, 1) == "1");
			}
			catch (Exception )
			{
				Client = null;
				//Console.WriteLine(ex.Message);
				return 2;
			}

			return 0;

		}

		// ------------------------------------------------------------
		//  1ビットを出力する
		//	  0:成功  / 0以外:失敗
		// ------------------------------------------------------------
		public UInt32 outputbit(int device, bool Bit)
		{
			try
			{
				if (Client == null)
				{
					Client = new TcpClient(conectedServer, connectedPort);
				}

				// サーバーにメッセージ送信
				int outbit = Bit ? 1 : 0;
				string command = "WR R" + device.ToString() + " " + outbit.ToString() + "\r"; //ビット

				Byte[] data = System.Text.Encoding.GetEncoding(932).GetBytes(command);

				string msg = "";

				lock (Client)
				{
					NetworkStream stream = Client.GetStream();
					stream.Write(data, 0, data.Length);
					//    Console.WriteLine("{0}", command);

					Stopwatch sw = new Stopwatch();
					sw.Start();

                    byte[] recv = new byte[4096];
					int len;
					System.IO.MemoryStream ms = new System.IO.MemoryStream();

					//すべて受信する
					//(無限ループに陥る恐れあり)
					do
					{
						//受信
						len = stream.Read(recv, 0, recv.Length);
						ms.Write(recv, 0, len);

						//文字列に変換する
						msg = Encoding.UTF8.GetString(ms.ToArray());
					}
					while (stream.DataAvailable);

					ms.Close();
				}

				string resCode = msg.Substring(0, 2);
                //if (resCode == "E0") Console.WriteLine(" デバイス番号異常 ");
                //if (resCode == "E1") Console.WriteLine(" コマンド異常 ");
                //if (resCode == "E2") Console.WriteLine(" プログラム未登録 ");
                //if (resCode == "E4") Console.WriteLine(" 書き込み禁止 ");
                //if (resCode == "E5") Console.WriteLine(" 本体エラー ");
                //if (resCode == "E6") Console.WriteLine(" コメントなし ");

				if (resCode != "OK") return 3;
			}
			catch (Exception )
			{
				Client = null;
				//Console.WriteLine(ex.Message);
				return 2;
			}

			return 0;

		}

		// ------------------------------------------------
		//  ワード読み込み
		//	  0:成功  / 0以外:失敗
		// ------------------------------------------------
		public UInt32 ReadD(int device, int readNum, out UInt16[] wordArray)
		{
			wordArray = new UInt16[readNum];

			try
			{
				if (Client == null)
				{
					Client = new TcpClient(conectedServer, connectedPort);
				}

                // サーバーにメッセージ送信
                string command = "RDS DM" + device.ToString() + ".H " + readNum.ToString() + "\r"; //16進16ビット

				lock (Client)
				{
 
                    Byte[] data = System.Text.Encoding.GetEncoding(932).GetBytes(command);

                    string msg = "";

					NetworkStream stream = Client.GetStream();
					stream.Write(data, 0, data.Length);
					//Console.WriteLine("送信: {0}", message);

					// 受信
					byte[] recv = new byte[4096];
					int len;
					System.IO.MemoryStream ms = new System.IO.MemoryStream();

					//すべて受信する
					//(無限ループに陥る恐れあり)
					do
					{
						//受信
						len = stream.Read(recv, 0, recv.Length);
						ms.Write(recv, 0, len);

						//文字列に変換する
						msg = Encoding.UTF8.GetString(ms.ToArray());
					}
					while (stream.DataAvailable);

					ms.Close();
                    msg.Replace("\r\n", "");

                    //Debug.Print(wordArray.Length.ToString() + "/" + readNum);

                    for (int i = 0; i < readNum; i++)
                    {
                        wordArray[i] = Convert.ToUInt16(msg.Substring(i * 5, 4), 16);
                    }

				}


			}
			catch (Exception )
			{
				Client = null;
				//Console.WriteLine(ex.Message);
				return 2;
			}

			return 0;
		}

		// ------------------------------------------------
		//  ワード書き込み
		//	  0:成功  / 0以外:失敗
        //      1回のコマンドでは最大1000ワード
		// ------------------------------------------------
		public UInt32 writeD(int device, UInt16[] wordArray)
		{
			try
			{
				if (Client == null)
				{
					Client = new TcpClient(conectedServer, connectedPort);
				}
                //Console.WriteLine("送信: {0}", device.ToString()+","+wordArray.Length.ToString());

                int times = wordArray.Length / 1000;    // 1000ワード送出
                int rest = wordArray.Length % 1000;     // 1000ワード未満

                int loops = times + (rest > 0 ? 1 : 0);

                for (int i = 0; i < loops; i++)
                {
                    lock (Client)
                    {
                        int first = device + i * 1000;  // 先頭
                        int length = 0;                 // 読み出し個数
                        if (rest == 0)
                        {
                            length = 1000;
                        }
                        else
                        {
                            if (i < loops-1 )
                            {
                                length = 1000;
                            }
                            else
                            {
                                length = rest;
                            }
                        }

                        // サーバーにメッセージ送信
    //                    string command = "WRS DM" + device.ToString() + ".H " + wordArray.Length.ToString(); //16進16ビット
                        string command = "WRS DM" + first.ToString() + ".H " + length.ToString(); //16進16ビット
                        //Console.WriteLine("送信: {0}", command);

                        for (int j = 0; j < length; j++)
                            command += " " + wordArray[i*1000+j].ToString("X4");
                        command += "\r";

                        Byte[] data = System.Text.Encoding.GetEncoding(932).GetBytes(command);

                        string msg = "";


                        NetworkStream stream = Client.GetStream();
                        stream.Write(data, 0, data.Length);
                        //Console.WriteLine("送信: {0}", message);


                        byte[] recv = new byte[4096];
                        int len;
                        System.IO.MemoryStream ms = new System.IO.MemoryStream();

                        //すべて受信する
                        //(無限ループに陥る恐れあり)
                        do
                        {
                            //受信
                            len = stream.Read(recv, 0, recv.Length);
                            ms.Write(recv, 0, len);

                            //文字列に変換する
                            msg = Encoding.UTF8.GetString(ms.ToArray());
                        }
                        while (stream.DataAvailable);

                        ms.Close();

                        string resCode = msg.Substring(0, 2);
                        //if (resCode == "E0") Console.WriteLine(" デバイス番号異常 ");
                        //if (resCode == "E1") Console.WriteLine(" コマンド異常 ");
                        //if (resCode == "E4") Console.WriteLine(" 書き込み禁止 ");

                        if (resCode != "OK")
                        {
                            return 3;
                        }
                    }
                }
			}
			catch (Exception )
			{
				Client = null;
				//Console.WriteLine(ex.Message);
				return 2;
			}

			return 0;

		}

		public UInt32 readD(int device, out Int32 value)
		{
			UInt16[] wordArray;// = new UInt16[2];

			// 2ワード読み込み
			UInt32 ret = ReadD(device, 2, out wordArray);

			UInt32 dwRet0 = (UInt32)wordArray[0];
			UInt32 dwRet1 = (UInt32)wordArray[1] << 16;
			dwRet0 = dwRet0 | dwRet1;

			value = (Int32)dwRet0;

			return ret;
		}

		public UInt32 writeD(int device, Int32 value)
		{
			UInt16[] wordArray = new UInt16[2];

			wordArray[0] = (UInt16)(((UInt32)value) & 0xFFFF);
			wordArray[1] = (UInt16)((((UInt32)value) >> 16) & 0xFFFF);

			// 2ワード読み込み
			return writeD(device, wordArray);
		}

        // 5/23鯨井追記
        /// <summary>
        /// PLCのDM0とDM1から行（Y）と列（X）の情報を読み取る
        /// </summary>
        /// <param name="row">行情報（DM0の値）</param>
        /// <param name="col">列情報（DM1の値）</param>
        /// <returns>0:成功、2:通信エラー</returns>
        public UInt32 ReadPositionFromPLC(out UInt16 row, out UInt16 col)
        {
            row = 0;
            col = 0;

            try
            {
                if (Client == null)
                    return 2;

                string command = "RD DM0 DM1\r"; // DM0, DM1の2つのワードを一括読出し
                byte[] data = Encoding.GetEncoding(932).GetBytes(command);
                string msg = "";

                lock (Client)
                {
                    NetworkStream stream = Client.GetStream();
                    stream.Write(data, 0, data.Length);

                    byte[] recv = new byte[4096];
                    int len;
                    MemoryStream ms = new MemoryStream();

                    do
                    {
                        len = stream.Read(recv, 0, recv.Length);
                        ms.Write(recv, 0, len);
                        msg = Encoding.UTF8.GetString(ms.ToArray());
                    }
                    while (stream.DataAvailable);

                    ms.Close();
                }

                msg = msg.Replace("\r\n", "").Trim();

                // 2つのワードが返ってくるはず → 分割して UInt16 へ変換
                string[] values = msg.Split(' ');

                if (values.Length >= 2)
                {
                    row = Convert.ToUInt16(values[0]);
                    col = Convert.ToUInt16(values[1]);
                    return 0;
                }
                else
                {
                    return 2;
                }
            }
            catch (Exception)
            {
                Client = null;
                return 2;
            }
        }


    }
}
