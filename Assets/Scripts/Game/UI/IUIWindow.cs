namespace Game
{
    public interface IUIWindow
    {
        void Show();
        void Hide();
        void Show(string message);
        bool IsVisible { get; }
    }
}