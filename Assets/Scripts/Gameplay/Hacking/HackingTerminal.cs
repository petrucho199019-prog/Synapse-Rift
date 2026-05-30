using System.Collections;
using UnityEngine;

namespace SynapseRift.Gameplay.Hacking
{
    public abstract class HackingTerminal : MonoBehaviour, IHackable
    {
        [Header("Hacking Settings")]
        [SerializeField] protected float hackDuration = 2.0f;
        [SerializeField] protected float cooldownDuration = 90.0f;

        public bool IsHacked { get; protected set; }
        public bool IsInCooldown { get; protected set; }
        public float HackingProgress { get; protected set; }

        protected Coroutine hackingCoroutine;

        public virtual void StartHacking()
        {
            if (IsInCooldown || IsHacked) return;

            if (hackingCoroutine != null) StopCoroutine(hackingCoroutine);
            hackingCoroutine = StartCoroutine(HackingProcess());
        }

        public virtual void StopHacking()
        {
            if (hackingCoroutine != null)
            {
                StopCoroutine(hackingCoroutine);
                hackingCoroutine = null;
            }
            HackingProgress = 0;
        }

        protected virtual IEnumerator HackingProcess()
        {
            HackingProgress = 0;
            while (HackingProgress < 1.0f)
            {
                HackingProgress += Time.deltaTime / hackDuration;
                yield return null;
            }

            CompleteHack();
        }

        public virtual void CompleteHack()
        {
            IsHacked = true;
            HackingProgress = 1.0f;
            hackingCoroutine = null;

            OnHackCompleted();
            StartCoroutine(CooldownProcess());
        }

        protected virtual IEnumerator CooldownProcess()
        {
            IsInCooldown = true;
            yield return new WaitForSeconds(cooldownDuration);
            ResetTerminal();
        }

        protected virtual void ResetTerminal()
        {
            IsHacked = false;
            IsInCooldown = false;
            HackingProgress = 0;
            OnTerminalReset();
        }

        protected abstract void OnHackCompleted();
        protected abstract void OnTerminalReset();
    }
}
