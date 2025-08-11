using Spine.Unity;
using UnityEngine;

namespace Battle.View
{
    public class SpineController : MonoBehaviour
    {
        private static readonly int Jump = Animator.StringToHash("Jump");
        private static readonly int Idle = Animator.StringToHash("Idle");
        
        [SerializeField] private Animator animator;

        public void SetJump()
        {
            animator.SetTrigger(Jump);
        }

        public void SetIdle()
        {
            animator.SetTrigger(Idle);
        }
    }
}