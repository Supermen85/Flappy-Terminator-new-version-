public class BirdHitter : Hitter
{
    protected override bool IsTargetHitted(IShootable shootable)
    {
        return shootable is Enemy;
    }
}
