using System.Collections.Generic;
using UnityEngine;

namespace HHG.Common.Runtime
{
    public partial class Playable
    {
        private static readonly Dictionary<System.Type, Actions> creators = new Dictionary<System.Type, Actions>();

        static Playable()
        {
            Register<Animation>(
                animation => animation.Play(), 
                animation => animation.Stop(),
                animation => animation.Pause(),
                animation => animation.Resume(),
                animation => animation.isPlaying);

            Register<Animator>(
                animator => animator.SetTrigger(animator.parameters[0].nameHash),
                animator => animator.SetTrigger(animator.parameters[1].nameHash),
                animator => animator.speed = 0f,
                animator => animator.speed = 1f,
                animator => animator.isActiveAndEnabled);

            Register<AudioSource>(
                audioSource => audioSource.Play(), 
                audioSource => audioSource.Stop(),
                audioSource => audioSource.Pause(),
                audioSource => audioSource.UnPause(),
                audioSource => audioSource.isPlaying);

            Register<ParticleSystem>(
                particleSystem => particleSystem.Play(false), 
                particleSystem => particleSystem.Stop(false),
                particleSystem => particleSystem.Pause(false),
                particleSystem => particleSystem.Play(false),
                particleSystem => particleSystem.isPlaying);

            Register<TimeEffectSource>(
                source => source.Play(),
                source => source.Stop(),
                isPlaying: source => source.IsPlaying);
        }

        public static void Register<T>(
            System.Action<T> play, 
            System.Action<T> stop = null, 
            System.Action<T> pause = null,
            System.Action<T> resume = null, 
            System.Func<T, bool> isPlaying = null) where T : Component
        {
            stop ??= _ => { };
            pause ??= _ => { };
            resume ??= _ => { };
            isPlaying ??= _ => false;

            creators[typeof(T)] = new Actions(
                component => play((T)component), 
                component => stop((T)component), 
                component => pause((T)component), 
                component => resume((T)component), 
                component => isPlaying((T)component));
        }

        public static void Unregister<T>() where T : Component
        {
            creators.Remove(typeof(T));
        }

        private static bool TryGetActions(System.Type type, out Actions actions)
        {
            System.Type current = type;
            while (current != null && current != typeof(MonoBehaviour))
            {
                if (creators.TryGetValue(current, out actions))
                {
                    return true;
                }
                current = current.BaseType;
            }
            actions = default;
            return false;
        }

        public static Playable Create(GameObject gameObject)
        {
            Playable root = new Playable();

            using (Pool.GetList(out List<Component> components))
            {
                gameObject.GetComponentsInChildren(true, components);

                foreach (Component component in components)
                {
                    System.Type type = component.GetType();

                    if (TryGetActions(type, out Actions actions))
                    {
                        Playable child = new Playable(
                            () => actions.Play(component), 
                            () => actions.Stop(component),
                            () => actions.Pause(component),
                            () => actions.Resume(component),
                            () => actions.IsPlaying(component));

                        root.Add(child);
                    }
                }
            }

            return root;
        }

        public static Playable Create<T>(
            GameObject gameObject, 
            System.Action<T> play, 
            System.Action<T> stop = null, 
            System.Action<T> pause = null, 
            System.Action<T> resume = null, 
            System.Func<T, bool> isPlaying = null) where T : Component
        {
            Playable root = new Playable();

            stop ??= _ => { };
            pause ??= _ => { };
            resume ??= _ => { };
            isPlaying ??= _ => false;
            
            using (Pool.GetList(out List<T> components))
            {
                gameObject.GetComponentsInChildren(components);

                foreach (T component in components)
                {
                    Playable child = new Playable(
                        () => play(component), 
                        () => stop(component),
                        () => pause(component),
                        () => resume(component),
                        () => isPlaying(component));

                    root.Add(child);
                }
            }

            return root;
        }


    }
}
