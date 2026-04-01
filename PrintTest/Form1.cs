using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrintTest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public void PrintPartLabel(string inputString)
        {
            // 2. 準備 bPAC 文件物件
            bpac.DocumentClass doc = new bpac.DocumentClass();

            // 替換成您剛剛存檔的 P-Touch 底板實際路徑
            string templatePath = @"C:\SourceCode\CS\PrintTest\Sample.lbx";

            try
            {
                // 3. 開啟標籤底板
                if (doc.Open(templatePath))
                {
                    // 4. 將輸入的字串，塞給底板上命名為 "PartBarcode" 的條碼物件
                    // bPAC 會自動把這個字串轉成漂亮的一維條碼
                    doc.GetObject("PartBarcode").Text = inputString;

                    // 5. 設定印表機名稱 (請去控制台確認您的 E850TKW 完整名稱)
                    doc.SetPrinter("Brother PT-E850TKW", false);

                    // 6. 執行列印
                    doc.StartPrint("", bpac.PrintOptionConstants.bpoDefault);
                    doc.PrintOut(1, bpac.PrintOptionConstants.bpoDefault); // 印出 1 張
                    doc.EndPrint();

                    // 關閉底板
                    doc.Close();

                    MessageBox.Show("條碼列印指令已送出！");
                }
                else
                {
                    MessageBox.Show("找不到標籤底板檔案，請確認路徑是否正確。");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"發生錯誤: {ex.Message}");
            }
            finally
            {
                // 釋放系統資源
                System.Runtime.InteropServices.Marshal.ReleaseComObject(doc);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. 取得使用者在 TextBox 輸入的字串
            string inputString = tbInputBarcode.Text.Trim();

            if (string.IsNullOrEmpty(inputString))
            {
                MessageBox.Show("請先輸入要轉換為條碼的字串！");
                return;
            }
            PrintPartLabel(inputString);
        }
    }
}
