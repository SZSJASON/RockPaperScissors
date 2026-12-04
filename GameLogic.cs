namespace RockPaperScissorsWinForms
{
    public enum Move
    {
        剪刀,
        石頭,
        布
    }

    public enum RoundResult
    {
        Draw,
        Win,
        Loss
    }

    public static class GameLogic
    {
        public static RoundResult DetermineResult(Move playerMove, Move computerMove)
        {
            if (!IsValidMove(playerMove))
                throw new System.ArgumentOutOfRangeException("playerMove");
            if (!IsValidMove(computerMove))
                throw new System.ArgumentOutOfRangeException("computerMove");

            if (playerMove == computerMove)
                return RoundResult.Draw;

            if ((playerMove == Move.剪刀 && computerMove == Move.布) ||
                (playerMove == Move.石頭 && computerMove == Move.剪刀) ||
                (playerMove == Move.布 && computerMove == Move.石頭))
                return RoundResult.Win;

            return RoundResult.Loss;
        }

        private static bool IsValidMove(Move move)
        {
            return move == Move.剪刀 || move == Move.石頭 || move == Move.布;
        }
    }
}
