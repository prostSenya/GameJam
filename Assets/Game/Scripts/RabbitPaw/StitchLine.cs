using Game.Scripts.AppleCutting;
using UnityEngine;

namespace Game.Scripts.RabbitPaw
{
    // Пунктир одного стежка. Идёт вдоль Z: минус — тело зайца, плюс — лапка. Y направлен к камере.
    [RequireComponent(typeof(CutLine))]
    public class StitchLine : MonoBehaviour
    {
        [SerializeField] private CutLine _line;
        [SerializeField, Min(0f), Tooltip("Чем меньше разрыв, тем короче стежок.")] private float _halfLength = 0.02f;

        public CutLine Line => _line;
        public float HalfLength => _halfLength;
    }
}
