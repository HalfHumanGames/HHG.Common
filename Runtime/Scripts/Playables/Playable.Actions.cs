namespace HHG.Common.Runtime
{
    public partial class Playable
    {
        private readonly struct Actions
        {
            public readonly System.Action<object> Play;
            public readonly System.Action<object> Stop;
            public readonly System.Action<object> Pause;
            public readonly System.Action<object> Resume;
            public readonly System.Func<object, bool> IsPlaying;

            public Actions(
                System.Action<object> play, 
                System.Action<object> stop = null, 
                System.Action<object> pause = null, 
                System.Action<object> resume = null,
                System.Func<object, bool> isPlaying = null)
            {
                Play = play;
                Stop = stop;
                Pause = pause;
                Resume = resume;
                IsPlaying = isPlaying;
            }
        }
    }
}
