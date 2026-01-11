using System.Collections.Generic;
using UnityEngine;

namespace MyStone
{
    public class StoneRays : MonoBehaviour
    {
        public List<RayGun> rayGuns;

        public bool IsHit()
        {
            foreach (var rayGun in rayGuns)
            {
                var success = rayGun.TryFire(out Transform hit);
                if (success)
                    return true;
            }

            return false;
        }
    }
}