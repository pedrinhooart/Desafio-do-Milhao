using UnityEngine;

namespace DesafioDoMilhao
{
    public sealed class FollowCamera : MonoBehaviour
    {
        private const float SnapDistance = 8f;
        public Transform target;
        private void LateUpdate()
        {
            if (target == null) return;
            var min = 4.5f;
            var max = WorldBuilder.ToWorldX(GameCatalog.WorldWidth) - 4.5f;
            var x = Mathf.Clamp(target.position.x, min, max);
            var goal = new Vector3(x, .2f, -10f);
            // Viagens pelo mapa (saltos maiores que meia tela) cortam direto, em vez de varrer o mundo inteiro.
            transform.position = Mathf.Abs(transform.position.x - x) > SnapDistance ? goal : Vector3.Lerp(transform.position, goal, Time.unscaledDeltaTime * 5f);
        }
    }
}
