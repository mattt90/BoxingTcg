namespace BoxingTcg;

public class Game
{
    public Board Board { get; set; } = new();

    private void ReducePhase()
    {
        sdfdsf
    }

    public void Play()
    {
        while (Board.Round < Board.FinalRound)
        {
            Board.P1.DrawHandLimt();
            Board.P2.DrawHandLimt();
            while (Board.Phase < Board.PhaseCount)
            {
                Board.P1.Draw();
                Board.P2.Draw();

                Board.P1.Play();
                Board.P2.Play();

                ReducePhase();

                if (IsFinished())
                {
                    return;
                }

                Board.Phase++;
            }

            Board.P1.Health += Board.P1.HealthRegen;
            Board.P2.Health += Board.P2.HealthRegen;
            Board.Round++;
        }
    }

    private bool IsFinished()
    {
        return Board.P1.Health <= 0 || Board.P2.Health <= 0;
    }
}