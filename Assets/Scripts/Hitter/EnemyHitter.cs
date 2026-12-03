public class EnemyHitter : Hitter
{
    protected override bool IsTargetHitted(IShootable shootable)
    {
        return shootable is Bird;
    }
}
