namespace Kalame_Yab
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.TxtSentences = new System.Windows.Forms.TextBox();
            this.TxtChar = new System.Windows.Forms.TextBox();
            this.BtnListWord = new System.Windows.Forms.Button();
            this.BtnCharCount = new System.Windows.Forms.Button();
            this.BtnWordCount = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.LblResultWordCount = new System.Windows.Forms.Label();
            this.LblResultCharCount = new System.Windows.Forms.Label();
            this.LblResultListWord = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // TxtSentences
            // 
            this.TxtSentences.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.TxtSentences.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtSentences.Location = new System.Drawing.Point(145, 89);
            this.TxtSentences.Multiline = true;
            this.TxtSentences.Name = "TxtSentences";
            this.TxtSentences.Size = new System.Drawing.Size(491, 75);
            this.TxtSentences.TabIndex = 0;
            this.TxtSentences.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // TxtChar
            // 
            this.TxtChar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.TxtChar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtChar.Location = new System.Drawing.Point(145, 219);
            this.TxtChar.Multiline = true;
            this.TxtChar.Name = "TxtChar";
            this.TxtChar.Size = new System.Drawing.Size(491, 75);
            this.TxtChar.TabIndex = 0;
            this.TxtChar.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // BtnListWord
            // 
            this.BtnListWord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.BtnListWord.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnListWord.Location = new System.Drawing.Point(145, 321);
            this.BtnListWord.Name = "BtnListWord";
            this.BtnListWord.Size = new System.Drawing.Size(109, 50);
            this.BtnListWord.TabIndex = 1;
            this.BtnListWord.Text = "لیست کلمات";
            this.BtnListWord.UseVisualStyleBackColor = false;
            this.BtnListWord.Click += new System.EventHandler(this.BtnListWord_Click);
            // 
            // BtnCharCount
            // 
            this.BtnCharCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.BtnCharCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCharCount.Location = new System.Drawing.Point(331, 321);
            this.BtnCharCount.Name = "BtnCharCount";
            this.BtnCharCount.Size = new System.Drawing.Size(109, 50);
            this.BtnCharCount.TabIndex = 1;
            this.BtnCharCount.Text = "تعداد حرف";
            this.BtnCharCount.UseVisualStyleBackColor = false;
            this.BtnCharCount.Click += new System.EventHandler(this.BtnCharCount_Click);
            // 
            // BtnWordCount
            // 
            this.BtnWordCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnWordCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnWordCount.Location = new System.Drawing.Point(516, 321);
            this.BtnWordCount.Name = "BtnWordCount";
            this.BtnWordCount.Size = new System.Drawing.Size(109, 50);
            this.BtnWordCount.TabIndex = 1;
            this.BtnWordCount.Text = "تعداد کلمه";
            this.BtnWordCount.UseVisualStyleBackColor = false;
            this.BtnWordCount.Click += new System.EventHandler(this.BtnWordCount_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(511, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "یک متن وارد کنید";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(488, 191);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(144, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "یک کارکتر وارد کنید";
            // 
            // LblResultWordCount
            // 
            this.LblResultWordCount.AutoSize = true;
            this.LblResultWordCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblResultWordCount.Location = new System.Drawing.Point(574, 387);
            this.LblResultWordCount.Name = "LblResultWordCount";
            this.LblResultWordCount.Size = new System.Drawing.Size(0, 20);
            this.LblResultWordCount.TabIndex = 3;
            // 
            // LblResultCharCount
            // 
            this.LblResultCharCount.AutoSize = true;
            this.LblResultCharCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblResultCharCount.Location = new System.Drawing.Point(387, 380);
            this.LblResultCharCount.Name = "LblResultCharCount";
            this.LblResultCharCount.Size = new System.Drawing.Size(0, 20);
            this.LblResultCharCount.TabIndex = 3;
            // 
            // LblResultListWord
            // 
            this.LblResultListWord.AutoSize = true;
            this.LblResultListWord.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblResultListWord.Location = new System.Drawing.Point(174, 374);
            this.LblResultListWord.Name = "LblResultListWord";
            this.LblResultListWord.Size = new System.Drawing.Size(0, 20);
            this.LblResultListWord.TabIndex = 3;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(145, 13);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 4;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.LblResultListWord);
            this.Controls.Add(this.LblResultCharCount);
            this.Controls.Add(this.LblResultWordCount);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BtnWordCount);
            this.Controls.Add(this.BtnCharCount);
            this.Controls.Add(this.BtnListWord);
            this.Controls.Add(this.TxtChar);
            this.Controls.Add(this.TxtSentences);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TxtSentences;
        private System.Windows.Forms.TextBox TxtChar;
        private System.Windows.Forms.Button BtnListWord;
        private System.Windows.Forms.Button BtnCharCount;
        private System.Windows.Forms.Button BtnWordCount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label LblResultWordCount;
        private System.Windows.Forms.Label LblResultCharCount;
        private System.Windows.Forms.Label LblResultListWord;
        private System.Windows.Forms.Button button1;
    }
}

