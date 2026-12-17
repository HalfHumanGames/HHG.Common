using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HHG.Common.Runtime
{
    public partial class Playable : CustomYieldInstruction
    {
        public override bool keepWaiting => IsPlaying;

        public bool IsPlaying => isPlaying?.Invoke() == true || children.Any(c => c.IsPlaying);

        private readonly System.Action play;
        private readonly System.Action stop;
        private readonly System.Action pause;
        private readonly System.Action resume;
        private readonly System.Func<bool> isPlaying;
        private readonly List<Playable> children = new List<Playable>();

        public event System.Action Played;
        public event System.Action Stopped;
        public event System.Action Paused;
        public event System.Action Resumed;

        public Playable()
        {

        }

        public Playable(
            System.Action play, 
            System.Action stop = null, 
            System.Action pause = null, 
            System.Action resume = null, 
            System.Func<bool> isPlaying = null)
        {
            this.play = play;
            this.stop = stop;
            this.pause = pause;
            this.resume = resume;
            this.isPlaying = isPlaying;
        }

        public CustomYieldInstruction Play()
        {
            play?.Invoke();
            Played?.Invoke();

            foreach (Playable child in children)
            {
                child.Play();
            }

            return this;
        }

        public void Stop()
        {
            stop?.Invoke();
            Stopped?.Invoke();

            foreach (Playable child in children)
            {
                child.Stop();
            }
        }

        public void Pause()
        {
            pause?.Invoke();
            Paused?.Invoke();

            foreach (Playable child in children)
            {
                child.Pause();
            }
        }

        public CustomYieldInstruction Resume()
        {
            resume?.Invoke();
            Resumed?.Invoke();

            foreach (Playable child in children)
            {
                child.Resume();
            }

            return this;
        }

        public void Add(Playable child)
        {
            if (child != null && !children.Contains(child))
            {
                children.Add(child);
            }
        }

        public void Remove(Playable child)
        {
            if (child != null && children.Contains(child))
            {
                children.Remove(child);
            }
        }

        public void AddRange(IEnumerable<Playable> childrenToAdd)
        {
            foreach (Playable child in childrenToAdd)
            {
                Add(child);
            }
        }

        public void RemoveRange(IEnumerable<Playable> childrenToRemove)
        {
            foreach (Playable child in childrenToRemove)
            {
                Remove(child);
            }
        }

        public void Clear()
        {
            children.Clear();
        }
    }
}
