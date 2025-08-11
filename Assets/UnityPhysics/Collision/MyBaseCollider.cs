using AE_BEPUPhysics_Addition.Interface;
using BEPUphysics;
using BEPUphysics.Entities;
using BEPUutilities;
using UnityPhysics.MyEntities;
using UnityPhysics.Tools;

namespace UnityPhysics.Collision
{
    public class MyBaseCollider : BaseCollider
    {
        public override void AddIntoSpace(Space space)
        {
            
        }

        public override void RemoveFromSpace(Space space)
        {
            
        }

        public void UpdatePosition(Vector3 pos)
        {
            transform.position = pos.ToUnityVector();
        }

        public void Freeze()
        {
            
        }
    }
}