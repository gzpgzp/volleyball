using UnityPhysics.MyEntities;
using BEPUphysics;
using BEPUphysics.BroadPhaseEntries;
using BEPUphysics.BroadPhaseEntries.MobileCollidables;
using BEPUphysics.CollisionRuleManagement;
using BEPUphysics.CollisionShapes;
using BEPUphysics.NarrowPhaseSystems.Pairs;
using BEPUphysics.CollisionTests;
namespace Battle.Entity
{
    public class GroundContext : BoxContext
    {
        public string ownerId;
    }

    public class Ground : BoxEntity
    {
        private string ownerId;
        private GroundContext groundContext;

        public override void Init(MyEntityContext ctx)
        {
            this.ctx = (BoxContext)ctx;
            ownerId = ((GroundContext)ctx).ownerId;
            CreateEntity();
            
            myShape.CollisionInformation.Events.ContactCreated += OnContactCreated;
        }

        private void OnContactCreated(EntityCollidable sender, Collidable other, CollidablePairHandler pair, ContactData contact)
        {
            var otherEntity = (other as EntityCollidable)?.Entity;
            
            if (otherEntity?.Tag is string tag)
            {
                if (tag == "VolleyBall")
                {
                    BattleEndLittleGameEvent.Trigger(ownerId);
                }
            }
        }
    }
}