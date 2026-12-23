namespace mini_game
{
    // INTERFACE: a list of methods a class promises to have.
    // The interface has no code itself; the class that implements it writes the code.
    // The game sends every mouse click to all objects that implement IClickable.
    public interface IClickable
    {
        void OnClick(MouseButtons button, int x, int y);
    }
}
