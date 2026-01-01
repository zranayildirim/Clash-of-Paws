using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatMovement : UnitMovementBase
{
    protected override Vector3 GetTargetPosition()
    {
        GameObject dogHouse = GameObject.FindWithTag("DogHouse");
        if (dogHouse != null)
        {
            Vector3 target = dogHouse.transform.position;
            target.y = transform.position.y;
            return target;
        }

        return transform.position;
    }
}
