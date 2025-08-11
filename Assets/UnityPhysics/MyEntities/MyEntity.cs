using AE_BEPUPhysics_Addition;
using BEPUphysics;
using BEPUphysics.BroadPhaseEntries.MobileCollidables;
using BEPUphysics.Entities;
using BEPUutilities;
using FixMath.NET;
using UnityPhysics.Collision;

namespace UnityPhysics.MyEntities
{
    public abstract class MyEntityContext
    {
        public int id;
        public bool isStatic;
        public Vector3 pos;
        public Quaternion rot;
        public Fix64 bounceForce;
        public string prefabPath;
    }

    public abstract class MyEntity
    {
        public abstract void Init(MyEntityContext ctx);
        public abstract void CreateEntity();
        public abstract void DestroyEntity();
        public abstract int GetId();
        public abstract void SetPos(Vector3 pos);
        public abstract Entity GetEntity();
        public abstract MyBaseCollider GetCollider();
        public abstract void UpdatePosition();
    }
}