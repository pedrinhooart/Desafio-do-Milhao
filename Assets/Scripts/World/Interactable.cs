using UnityEngine;

namespace DesafioDoMilhao
{
    public enum InteractionType { Portal, Npc, Sign, Chest, FinalChest }

    public sealed class Interactable : MonoBehaviour
    {
        public string id;
        public string displayName;
        [TextArea] public string message;
        public InteractionType type;
        public int categoryIndex = -1;
        public int reward;
    }
}
