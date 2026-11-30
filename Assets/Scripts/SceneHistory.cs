// Remembers the last scene we were in, thanks to UIButtons.LoadScene
// Only used for ControlsScreenQuit so far.
// Doesn't need to go on any object in any scene because it's static.
public static class SceneHistory
{
    public static string PreviousScene = "";
}