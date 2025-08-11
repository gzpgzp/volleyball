using AE_BEPUPhysics_Addition;
using UnityEngine;

namespace UnityPhysics.Tools
{
    public static class Vector3Tool
    {
        public static Vector3 ToUnityVector(this BEPUutilities.Vector3 vector)
        {
            return new Vector3(vector.X.ToFloat(), vector.Y.ToFloat(), vector.Z.ToFloat());
        }
    }
}