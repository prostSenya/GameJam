using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using Game.Scripts.Lighting;
using Game.Scripts.Story;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Scripts.Finale
{
    // Квартира через много лет. Всё, что появляется только в финале, до него выключено.
    public class FinaleStage : MonoBehaviour
    {
        [SerializeField] private HomeLighting _lighting;
        [SerializeField, Tooltip("Люди, большая кровать и дочь. До финала выключены.")] private GameObject _finaleObjects;
        [SerializeField, Tooltip("Детские вещи, продукты и сама маленькая дочка. В финале их нет.")] private GameObject[] _removedObjects = new GameObject[0];
        [SerializeField, Tooltip("Тёплая цветокоррекция поверх холодной. Её вес растёт, когда мама тянется к дочери.")] private Volume _warmVolume;
        [SerializeField, Tooltip("Здесь мама стоит, когда вошла домой.")] private Transform _entrancePoint;
        [SerializeField, Tooltip("Шоколадка в руках у мамы.")] private Transform _chocolate;

        [Header("Люди")]
        [SerializeField, Tooltip("Отсюда мама впервые видит людей.")] private PlayerZone _strangersZone;
        [SerializeField, Tooltip("Проход в детскую.")] private PlayerZone _kidsRoomZone;

        [Header("Кровать")]
        [SerializeField] private PlayerZone _bedZone;
        [SerializeField] private OldDaughter _daughter;
        [SerializeField] private FinaleRabbit _rabbit;
        [SerializeField, Tooltip("В кадре шов зайца и шрам на запястье дочери.")] private Transform _seamView;
        [SerializeField, Tooltip("В кадре лицо дочери.")] private Transform _faceView;
        [SerializeField, Tooltip("Сюда мама протягивает шоколадку.")] private Transform _chocolatePoint;

        public Transform EntrancePoint => _entrancePoint;
        public Transform Chocolate => _chocolate;
        public PlayerZone StrangersZone => _strangersZone;
        public PlayerZone KidsRoomZone => _kidsRoomZone;
        public PlayerZone BedZone => _bedZone;
        public OldDaughter Daughter => _daughter;
        public FinaleRabbit Rabbit => _rabbit;
        public Transform SeamView => _seamView;
        public Transform FaceView => _faceView;
        public Transform ChocolatePoint => _chocolatePoint;

        public void Show()
        {
            _lighting.Apply(LightingStage.Finale);
            _finaleObjects.SetActive(true);

            foreach (GameObject removedObject in _removedObjects)
            {
                removedObject.SetActive(false);
            }
        }

        /// <summary>Тепло медленно расходится по комнате.</summary>
        public UniTask WarmUpAsync(float duration, CancellationToken cancellationToken)
        {
            return SmoothTransition.RunAsync(duration, progress => _warmVolume.weight = progress, cancellationToken);
        }
    }
}
