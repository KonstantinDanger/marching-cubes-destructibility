using UnityEngine;

namespace ProjectKCPC.Scripts
{
    public interface IWarpable 
    {
        void Warp(Vector3 position, Quaternion rotation);
    }
}
