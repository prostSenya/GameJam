using UnityEngine;

namespace Game.Scripts.AppleCutting
{
    // Пунктир, который показывает, как идёт разрез: пройденная часть зелёная, при ошибке вся линия красная.
    public class CutLine : MonoBehaviour
    {
        [SerializeField] private Renderer[] _dashes = new Renderer[0];
        [SerializeField] private Material _idleMaterial;
        [SerializeField] private Material _correctMaterial;
        [SerializeField] private Material _wrongMaterial;

        public void Show(CutStroke stroke)
        {
            foreach (Renderer dash in _dashes)
            {
                dash.sharedMaterial = GetMaterial(stroke, dash.transform.localPosition.z);
            }
        }

        private Material GetMaterial(CutStroke stroke, float position)
        {
            if (stroke.State == CutStrokeState.Wrong)
            {
                return _wrongMaterial;
            }

            return stroke.IsPassed(position) ? _correctMaterial : _idleMaterial;
        }
    }
}
