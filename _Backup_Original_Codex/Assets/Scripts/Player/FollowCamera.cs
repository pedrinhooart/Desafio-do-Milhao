using UnityEngine;

namespace DesafioDoMilhao
{
    public sealed class FollowCamera : MonoBehaviour
    {
        public Transform target;
        private void LateUpdate()
        {
            if (target == null) return;
            var min = 4.5f;
            var max = WorldBuilder.ToWorldX(GameCatalog.WorldWidth) - 4.5f;
            var x = Mathf.Clamp(target.position.x, min, max);
            transform.position = Vector3.Lerp(transform.position, new Vector3(x, .2f, -10f), Time.unscaledDeltaTime * 5f);
        }
    }
}
