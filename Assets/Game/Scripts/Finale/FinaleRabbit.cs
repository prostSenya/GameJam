using System;
using Game.Scripts.Interaction;
using Game.Scripts.RabbitPaw;
using UnityEngine;

namespace Game.Scripts.Finale
{
    // Тот же заяц через много лет: ткань выцвела, шов сохранил цвет ниток.
    public class FinaleRabbit : MonoBehaviour
    {
        [SerializeField] private TornRabbit _rabbit;
        [SerializeField, Tooltip("Ухо. Доступно, только пока ждёт игрока.")] private InteractionPoint _ear;
        [SerializeField, Tooltip("Бледные снежинки, которые поднимаются от уха.")] private ParticleSystem _snow;
        [SerializeField] private Thread[] _threads = new Thread[0];

        public InteractionPoint Ear => _ear;

        public void ShowSeam(ThreadColor color)
        {
            _rabbit.ShowSewn(GetMaterial(color));
        }

        public void PlaySnow()
        {
            _snow.Play();
        }

        private Material GetMaterial(ThreadColor color)
        {
            foreach (Thread thread in _threads)
            {
                if (thread.Color == color)
                {
                    return thread.Material;
                }
            }

            throw new InvalidOperationException($"Для ниток {color} нет материала в {name}.");
        }

        [Serializable]
        private class Thread
        {
            [SerializeField] private ThreadColor _color;
            [SerializeField] private Material _material;

            public ThreadColor Color => _color;
            public Material Material => _material;
        }
    }
}
