using MineFramework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GetDirNames
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();   

            ArrayList drNames = new ArrayList();

            string targetPath = textBox2.Text;
            if (string.IsNullOrEmpty(targetPath))
            {
                MessageBox.Show("경로를 입력하세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            getDirectoryNameList(targetPath, drNames);

            foreach (string drName in drNames)
            {
                if (drName != null)
                {
                    textBox1.AppendText(drName + Environment.NewLine);
                }
            }
        }

        /// <summary>
        /// 디렉토리 (하위포함) 명을 가져옵니다.
        /// </summary>
        /// <param name="_dirPath"></param>
        /// <param name="dirList"></param>
        /// <returns></returns>
        public static ArrayList getDirectoryNameList(string _dirPath, ArrayList dirList)
        {
            try
            {
                DirectoryInfo di = new DirectoryInfo(_dirPath);
                foreach (DirectoryInfo sd in di.GetDirectories())
                {
                    dirList.Add(sd.Name);
                    getDirectoryNameList(sd.FullName, dirList);
                }
            }
            catch (Exception e)
            {
                return null;
            }
            finally
            {
            }
            return dirList;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox2.Clear();

            folderBrowserDialog1.Description = "폴더를 선택하세요";
            folderBrowserDialog1.RootFolder = Environment.SpecialFolder.MyComputer;
            DialogResult dr = folderBrowserDialog1.ShowDialog();

            if (dr == DialogResult.OK)
            {
                string filePath = folderBrowserDialog1.SelectedPath;
                textBox2.Text = filePath;
            }
            else
            {
                MessageBox.Show("경로을 선택하지 않았습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
