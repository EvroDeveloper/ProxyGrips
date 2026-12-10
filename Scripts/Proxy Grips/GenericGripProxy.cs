using UnityEngine;
using SLZ.Marrow;

namespace GripProxy.Grips
{
    [AddComponentMenu("MarrowSDK/Grips/Generic Grip (Proxy)")]
    public class GenericGripProxy : GripProxy<GenericGrip>
    {
        [Space(10)]
        [Header("Required Settings")]
        public new Collider collider;

        protected override string gripName => "gen_grip";
        protected override Collider Collider => collider;

        public override void SetupGrip(GenericGrip createdGrip)
        {
            if(collider is MeshCollider meshCollider)
            {
                if(!createdGrip.TryGetComponent<MeshCollider>(out var newCol))
                    newCol = createdGrip.gameObject.AddComponent<MeshCollider>();
                newCol.sharedMesh = meshCollider.sharedMesh;
                newCol.convex = true;
                newCol.isTrigger = true;
            }
            else if (collider is CapsuleCollider capsuleCollider)
            {
                if(!createdGrip.TryGetComponent<CapsuleCollider>(out var newCol))
                    newCol = createdGrip.gameObject.AddComponent<CapsuleCollider>();
                newCol.center = capsuleCollider.center;
                newCol.radius = capsuleCollider.radius;
                newCol.height = capsuleCollider.height;
                newCol.direction = capsuleCollider.direction;
                newCol.isTrigger = true;
            }
            else if (collider is BoxCollider boxCollider)
            {
                if(!createdGrip.TryGetComponent<BoxCollider>(out var newCol))
                    newCol = createdGrip.gameObject.AddComponent<BoxCollider>();
                newCol.center = boxCollider.center;
                newCol.size = boxCollider.size;
                newCol.isTrigger = true;
            }
            else if (collider is SphereCollider sphereCollider)
            {
                if(!createdGrip.TryGetComponent<SphereCollider>(out var newCol))
                    newCol = createdGrip.gameObject.AddComponent<SphereCollider>();
                newCol.center = sphereCollider.center;
                newCol.radius = sphereCollider.radius;
                newCol.isTrigger = true;
            }

            DefaultSetupGrip(createdGrip, FindHandPose("SoftGrab"));

            createdGrip.radius = 1f;
        }
    }
}