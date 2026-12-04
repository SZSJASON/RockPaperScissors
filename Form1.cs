using System;
using System.Windows.Forms;

namespace RockPaperScissorsWinForms
{
    public partial class Form1 : Form
    {
        private readonly Random random = new Random();
        private int wins;
        private int losses;
        private int draws;

        public Form1()
        {
            InitializeComponent();
            UpdateRecord();
        }

        private void MoveButton_Click(object sender, EventArgs e)
        {
            var playerMove = (Move)((Button)sender).Tag;
            var computerMove = (Move)random.Next(0, 3);
            lblPlayerMove.Text = "玩家出拳：" + playerMove;
            lblComputerMove.Text = "電腦出拳：" + computerMove;

            var result = GameLogic.DetermineResult(playerMove, computerMove);
            if (result == RoundResult.Draw)
            {
                draws++;
                lblResult.Text = "本局結果：平手！";
            }
            else if (result == RoundResult.Win)
            {
                wins++;
                lblResult.Text = "本局結果：你贏了！";
            }
            else
            {
                losses++;
                lblResult.Text = "本局結果：你輸了！";
            }
            UpdateRecord();
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            wins = losses = draws = 0;
            lblPlayerMove.Text = "玩家出拳：尚未出拳";
            lblComputerMove.Text = "電腦出拳：尚未出拳";
            lblResult.Text = "本局結果：請選擇一個拳法開始遊戲";
            UpdateRecord();
        }

        private void UpdateRecord()
        {
            lblRecord.Text = string.Format("累計戰績：勝 {0}　敗 {1}　平手 {2}", wins, losses, draws);
        }
    }
}
