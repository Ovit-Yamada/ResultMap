using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;


namespace ResultMap // 5/20 鯨井追記 多重起動防止
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            string mutexName = "ResultMapApp_Mutex_UniqueName";
            Mutex mutex = new Mutex(false, mutexName);
            bool hasHandle = false;

            try
            {
                try
                {
                    hasHandle = mutex.WaitOne(0, false);
                }
                catch (AbandonedMutexException)
                {
                    hasHandle = true;
                }

                if (!hasHandle)
                {
                    MessageBox.Show("すでにアプリケーションが起動しています。", "多重起動防止", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new FormResultMap()); // ← 起動するフォームの名前

            }
            finally
            {
                if (hasHandle)
                    mutex.ReleaseMutex();
                mutex.Close();
            }
        }
    }
}


