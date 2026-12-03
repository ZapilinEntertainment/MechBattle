using System;
using Unity.Mathematics;
using UnityEngine;

namespace ZE.MechBattle
{
    [Serializable]
    public struct ColliderSetupInfo
    {
        public ColliderType ColliderType;
        public float3 LocalPosition;
        public quaternion LocalRotation;
        public float3 Size;
        public float ActivityRadius;

        public ColliderSetupInfo(BoxCollider boxCollider) : this(boxCollider, CalculateActivityRangeByBoxExtents(boxCollider.size)) { }

        public ColliderSetupInfo(BoxCollider boxCollider, float activityRadius)
        {
            ColliderType = ColliderType.Box;
            LocalPosition = boxCollider.center;
            LocalRotation = quaternion.identity;
            Size = boxCollider.size;
            ActivityRadius = activityRadius;
        }

        public ColliderSetupInfo(SphereCollider sphereCollider) : this(sphereCollider, CalculateActivityRangeBySphereRadius(sphereCollider.radius)) { }
        public ColliderSetupInfo(SphereCollider sphereCollider, float activityRadius)
        {
            ColliderType = ColliderType.Sphere;
            LocalPosition = sphereCollider.center;
            LocalRotation = quaternion.identity;
            Size = sphereCollider.radius * new float3(1,1,1);
            ActivityRadius = activityRadius;
        }


        public static float CalculateActivityRangeByBoxExtents(float3 extents) => GameConstants.BOX_COLLIDER_DISABLE_DISTANCE_CF * math.sqrt(extents.x * extents.x + extents.y * extents.y + extents.z * extents.z);

        public static float CalculateActivityRangeBySphereRadius(float sphereRadius) => GameConstants.SPHERE_COLLIDER_DISABLE_DISTANCE_CF * 1.612f * sphereRadius;

    }

    public enum ColliderType : byte
    {
        Box, Sphere
    }
}
