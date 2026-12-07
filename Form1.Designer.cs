namespace RockPaperScissorsWinForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPlayerMove;
        private System.Windows.Forms.Label lblComputerMove;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblRecord;
        private System.Windows.Forms.Button btnScissors;
        private System.Windows.Forms.Button btnRock;
        private System.Windows.Forms.Button btnPaper;
        private System.Windows.Forms.Button btnReset;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblPlayerMove = new System.Windows.Forms.Label();
            this.lblComputerMove = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblRecord = new System.Windows.Forms.Label();
            this.btnScissors = new System.Windows.Forms.Button();
            this.btnRock = new System.Windows.Forms.Button();
            this.btnPaper = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Microsoft JhengHei UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(35, 70, 110);
            this.lblTitle.Location = new System.Drawing.Point(28, 22);
            this.lblTitle.Size = new System.Drawing.Size(424, 42);
            this.lblTitle.Text = "剪刀、石頭、布";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // buttons
            this.btnScissors.Location = new System.Drawing.Point(40, 82);
            this.btnScissors.Size = new System.Drawing.Size(120, 48);
            this.btnScissors.BackColor = System.Drawing.Color.FromArgb(91, 155, 213);
            this.btnScissors.ForeColor = System.Drawing.Color.White;
            this.btnScissors.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnScissors.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(58, 112, 166);
            this.btnScissors.FlatAppearance.BorderSize = 1;
            this.btnScissors.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnScissors.Text = "剪刀";
            this.btnScissors.Tag = 0;
            this.btnScissors.UseVisualStyleBackColor = false;
            this.btnScissors.Click += new System.EventHandler(this.MoveButton_Click);
            this.btnRock.Location = new System.Drawing.Point(180, 82);
            this.btnRock.Size = new System.Drawing.Size(120, 48);
            this.btnRock.BackColor = System.Drawing.Color.FromArgb(91, 155, 213);
            this.btnRock.ForeColor = System.Drawing.Color.White;
            this.btnRock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRock.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(58, 112, 166);
            this.btnRock.FlatAppearance.BorderSize = 1;
            this.btnRock.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnRock.Text = "石頭";
            this.btnRock.Tag = 1;
            this.btnRock.UseVisualStyleBackColor = false;
            this.btnRock.Click += new System.EventHandler(this.MoveButton_Click);
            this.btnPaper.Location = new System.Drawing.Point(320, 82);
            this.btnPaper.Size = new System.Drawing.Size(120, 48);
            this.btnPaper.BackColor = System.Drawing.Color.FromArgb(91, 155, 213);
            this.btnPaper.ForeColor = System.Drawing.Color.White;
            this.btnPaper.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPaper.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(58, 112, 166);
            this.btnPaper.FlatAppearance.BorderSize = 1;
            this.btnPaper.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnPaper.Text = "布";
            this.btnPaper.Tag = 2;
            this.btnPaper.UseVisualStyleBackColor = false;
            this.btnPaper.Click += new System.EventHandler(this.MoveButton_Click);
            // result labels
            this.lblPlayerMove.AutoSize = false;
            this.lblPlayerMove.Font = new System.Drawing.Font("Microsoft JhengHei UI", 11F);
            this.lblPlayerMove.ForeColor = System.Drawing.Color.FromArgb(45, 65, 85);
            this.lblPlayerMove.Location = new System.Drawing.Point(48, 154);
            this.lblPlayerMove.Size = new System.Drawing.Size(400, 30);
            this.lblPlayerMove.Text = "玩家出拳：尚未出拳";
            this.lblPlayerMove.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblComputerMove.AutoSize = false;
            this.lblComputerMove.Font = new System.Drawing.Font("Microsoft JhengHei UI", 11F);
            this.lblComputerMove.ForeColor = System.Drawing.Color.FromArgb(45, 65, 85);
            this.lblComputerMove.Location = new System.Drawing.Point(48, 192);
            this.lblComputerMove.Size = new System.Drawing.Size(400, 30);
            this.lblComputerMove.Text = "電腦出拳：尚未出拳";
            this.lblComputerMove.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblResult.AutoSize = false;
            this.lblResult.Font = new System.Drawing.Font("Microsoft JhengHei UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblResult.ForeColor = System.Drawing.Color.FromArgb(35, 90, 145);
            this.lblResult.Location = new System.Drawing.Point(48, 230);
            this.lblResult.Size = new System.Drawing.Size(400, 34);
            this.lblResult.Text = "本局結果：請選擇一個拳法開始遊戲";
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRecord.AutoSize = false;
            this.lblRecord.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRecord.ForeColor = System.Drawing.Color.FromArgb(35, 70, 110);
            this.lblRecord.Location = new System.Drawing.Point(48, 278);
            this.lblRecord.Size = new System.Drawing.Size(400, 34);
            this.lblRecord.Text = "累計戰績：勝 0　敗 0　平手 0";
            this.lblRecord.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnReset.Location = new System.Drawing.Point(162, 330);
            this.btnReset.Size = new System.Drawing.Size(156, 42);
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(225, 237, 249);
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(35, 70, 110);
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(125, 165, 205);
            this.btnReset.FlatAppearance.BorderSize = 1;
            this.btnReset.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReset.Text = "重置戰績";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.ResetButton_Click);
            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 400);
            this.BackColor = System.Drawing.Color.FromArgb(232, 246, 239);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnScissors);
            this.Controls.Add(this.btnRock);
            this.Controls.Add(this.btnPaper);
            this.Controls.Add(this.lblPlayerMove);
            this.Controls.Add(this.lblComputerMove);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblRecord);
            this.Controls.Add(this.btnReset);
            this.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "剪刀、石頭、布";
            this.ResumeLayout(false);
        }
    }
}
