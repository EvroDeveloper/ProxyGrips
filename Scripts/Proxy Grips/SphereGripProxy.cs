using UnityEngine;
using SLZ.Marrow;

namespace GripProxy.Grips
{
    [AddComponentMenu("MarrowSDK/Grips/Sphere Grip (Proxy)")]
    public class SphereGripProxy : GripProxy<SphereGrip>
    {
        [Header("Required Settings")]
        public SphereCollider sphereCollider;

        protected override string gripName => "sph_grip";
        protected override Collider Collider => sphereCollider;

        public override void SetupGrip(SphereGrip createdGrip)
        {
            SphereCollider triggerSphere = createdGrip.gameObject.AddComponent<SphereCollider>();
            triggerSphere.center = sphereCollider.center;
            triggerSphere.radius = sphereCollider.radius;
            triggerSphere.isTrigger = true;

            if(createdGrip.targetTransform == null)
            {
                Transform target = new GameObject("target").transform;
                target.SetParent(createdGrip.transform);
                createdGrip.targetTransform = target;
            }
            createdGrip.targetTransform.SetLocalPositionAndRotation(sphereCollider.center, Quaternion.identity);

            DefaultSetupTargetGrip(createdGrip, FindHandPose("SphereGrip"));

            createdGrip.radius = sphereCollider.radius * sphereCollider.transform.localScale.x;

            createdGrip.autoConfigure = true;
            createdGrip.dynamicFriction = 0.7f;
            createdGrip.staticFriction = 0.9f;
        }
    }
}