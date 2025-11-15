using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kalame_Yab
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnWordCount_Click(object sender, EventArgs e)
        {

            if(TxtChar.Text!="")
            {
                int tedad = 0;
                var text = TxtSentences.Text;
                string str = TxtChar.Text.ToString();
                char ch = str[0];
                var words = text.Split(' ');
                foreach(var item in words)
                {                    
                    string charWord = item;
                    foreach(char charecters in charWord)
                    {
                        if(charecters == ch)
                        {
                            tedad++;
                            break;
                        }

                    }

                }
                LblResultWordCount.Text = tedad.ToString();
            }
            else
            {
                MessageBox.Show("داده های مورد نظر را وارد کنبد");
            }
            
        }

        private void BtnCharCount_Click(object sender, EventArgs e)
        {
            if (TxtChar.Text != "")
            {
                int tedad = 0;
                var text = TxtSentences.Text;
                string str = TxtChar.Text.ToString();
                char ch = str[0];
                var words = text.Split(' ');
                foreach (var item in words)
                {
                    string charWord = item;
                    foreach (char charecters in charWord)
                    {
                        if (charecters == ch)
                        {
                            tedad++;
                        }

                    }

                }
                LblResultCharCount.Text = tedad.ToString();
            }
            else
            {
                MessageBox.Show("داده های مورد نظر را وارد کنبد");
            }

        }

        private void BtnListWord_Click(object sender, EventArgs e)
        {
            if (TxtChar.Text != "")
            {
                int tedad = 0;
                var text = TxtSentences.Text;
                string str = TxtChar.Text.ToString();
                char ch = str[0];
                var words = text.Split(' ');
                foreach (var item in words)
                {
                    string charWord = item;
                    foreach (char charecters in charWord)
                    {
                        if (charecters == ch)
                        {
                            LblResultListWord.Text += charWord+" ";
                            break;
                        }

                    }

                }
                LblResultWordCount.Text = tedad.ToString();
            }
            else
            {
                MessageBox.Show("داده های مورد نظر را وارد کنبد");
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var frm = new FrmGridView();
            frm.ShowDialog();
        }
    }
}
