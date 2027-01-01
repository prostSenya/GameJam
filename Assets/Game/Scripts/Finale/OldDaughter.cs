using UnityEngine;

namespace Game.Scripts.Finale
{
    // Дочка через много лет. Лежит неподвижно, глаза нарисованы на текстуре.
    public class OldDaughter : MonoBehaviour
    {
        [SerializeField] private Renderer _body;
        [SerializeField, Tooltip("Тот же материал, что на теле, но с открытыми глазами.")] private Material _openEyes;

        public void OpenEyes()
        {
            _body.sharedMaterial = _openEyes;
        }
    }
}
