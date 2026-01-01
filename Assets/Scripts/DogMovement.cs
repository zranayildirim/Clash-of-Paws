using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DogMovement : UnitMovementBase
{
    protected override Vector3 GetTargetPosition()
    {
        GameObject house = GameObject.FindWithTag("House");
        if (house != null)
        {
            Vector3 target = house.transform.position;
            target.y = transform.position.y;
            return target;
        }

        return transform.position;
    }
}
