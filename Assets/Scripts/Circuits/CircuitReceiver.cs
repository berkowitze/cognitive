using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.Scripts.Circuits
{
    [RequireComponent(typeof(Animator))]
    public class CircuitReceiver : MonoBehaviour
    {
        public AnimationClip activateAnimation;
        [ReadOnly(true)] public UnityEvent<CircuitReceiver> OnAnimationFinished;

        private bool isActive = false;
        private Animator animator;
        private bool playingAnimation = false;
        private float timeUntilAnimationFinished = 0;

        void Awake()
        {
            animator = GetComponent<Animator>();
        }

        void Update()
        {
            if (!playingAnimation) return;
            // if (animator.GetCurrentAnimatorStateInfo(0).IsName("Empty")) return;
            timeUntilAnimationFinished -= Time.deltaTime;
            if (timeUntilAnimationFinished <= 0)
            {
                playingAnimation = false;
                OnAnimationFinished?.Invoke(this);
            }

        }

        public bool Toggle()
        {
            if (playingAnimation) return false;
            isActive = !isActive;
            playingAnimation = true;

            animator.Play(isActive ? "Activate" : "Deactivate", layer: 0, normalizedTime: 0);
            timeUntilAnimationFinished = activateAnimation.length;

            return true;
        }
    }

}