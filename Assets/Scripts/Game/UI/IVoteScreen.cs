namespace Game
{
    public interface IVoteScreen : IUIWindow
    {
        void ShowCountdown(int startValue);
        void UpdateVoteCount(int count);
        void UpdateCountdown(int value);
    }
}