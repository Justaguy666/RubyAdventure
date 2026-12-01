using UnityEngine;

namespace Player.Party
{
    public class HeroInfo : MonoBehaviour
    {
        [SerializeField] private Sprite portrait;

        public Sprite Portrait => portrait;
    }
}
