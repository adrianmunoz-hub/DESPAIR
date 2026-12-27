using System;
using UnityEngine;

namespace Despair.Core
{
    /// <summary>Necesidades básicas y sentido de supervivencia. Datos preparados para UI y guardado.</summary>
    public sealed class SurvivalSystem : MonoBehaviour
    {
        [Header("Estado")]
        [SerializeField, Range(0f, 100f)] private float health = 100f;
        [SerializeField, Range(0f, 100f)] private float hunger = 100f;
        [SerializeField, Range(0f, 100f)] private float thirst = 100f;

        [Header("Consumo por minuto")]
        [SerializeField, Min(0f)] private float hungerDrainPerMinute = 1.2f;
        [SerializeField, Min(0f)] private float thirstDrainPerMinute = 1.8f;

        [Header("Sentido de supervivencia")]
        [SerializeField, Min(0.1f)] private float senseDuration = 10f;
        [SerializeField, Min(0f)] private float senseCooldown = 10f;

        private float senseRemaining;
        private float cooldownRemaining;

        public float Health => health;
        public float Hunger => hunger;
        public float Thirst => thirst;
        public bool IsSenseActive => senseRemaining > 0f;
        public float SenseRemaining => senseRemaining;
        public float SenseCooldownRemaining => cooldownRemaining;

        public event Action Changed;
        public event Action SenseStarted;
        public event Action SenseEnded;

        private void Update()
        {
            float dt = Time.deltaTime;
            hunger = Mathf.Max(0f, hunger - hungerDrainPerMinute * dt / 60f);
            thirst = Mathf.Max(0f, thirst - thirstDrainPerMinute * dt / 60f);

            if (senseRemaining > 0f)
            {
                senseRemaining = Mathf.Max(0f, senseRemaining - dt);
                if (senseRemaining <= 0f) SenseEnded?.Invoke();
            }
            if (cooldownRemaining > 0f)
                cooldownRemaining = Mathf.Max(0f, cooldownRemaining - dt);

            Changed?.Invoke();
        }

        public bool TryActivateSense()
        {
            if (senseRemaining > 0f || cooldownRemaining > 0f) return false;
            senseRemaining = senseDuration;
            cooldownRemaining = senseDuration + senseCooldown;
            SenseStarted?.Invoke();
            return true;
        }

        public void ConsumeFood(float amount) => SetNeed(ref hunger, amount);
        public void ConsumeWater(float amount) => SetNeed(ref thirst, amount);

        public void RestoreHealth(float amount)
        {
            health = Mathf.Clamp(health + Mathf.Max(0f, amount), 0f, 100f);
            Changed?.Invoke();
        }

        public void ApplyDamage(float amount)
        {
            health = Mathf.Clamp(health - Mathf.Max(0f, amount), 0f, 100f);
            Changed?.Invoke();
        }

        public void RestoreNeeds(float food, float water)
        {
            hunger = Mathf.Clamp(hunger + Mathf.Max(0f, food), 0f, 100f);
            thirst = Mathf.Clamp(thirst + Mathf.Max(0f, water), 0f, 100f);
            Changed?.Invoke();
        }

        public void LoadState(float savedHealth, float savedHunger, float savedThirst)
        {
            health = Mathf.Clamp(savedHealth, 0f, 100f);
            hunger = Mathf.Clamp(savedHunger, 0f, 100f);
            thirst = Mathf.Clamp(savedThirst, 0f, 100f);
            Changed?.Invoke();
        }

        private void SetNeed(ref float value, float amount)
        {
            value = Mathf.Clamp(value + Mathf.Max(0f, amount), 0f, 100f);
            Changed?.Invoke();
        }
    }
}