using UnityEngine;

public abstract class UnitMovementBase : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;

    protected bool isFighting = false;
    protected Animator anim;

    protected virtual void Start()
    {
        anim = GetComponent<Animator>();
    }

    protected virtual void Update()
    {
        if (isFighting)
        {
            if (anim != null)
            {
                anim.SetBool("isMoving", false);
                anim.SetBool("isAttacking", true);
            }
            return; 
        }

        Vector3 targetPos = GetTargetPosition();
        Vector3 oldPos = transform.position;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            moveSpeed * Time.deltaTime
        );

        bool actuallyMoving = (transform.position != oldPos);

        if (anim != null)
        {
            anim.SetBool("isMoving", actuallyMoving);
            if (!actuallyMoving)
            {
                anim.SetBool("isAttacking", false);
            }
        }
    }

    public void SetFighting(bool fighting)
    {
        isFighting = fighting;

        if (anim != null)
        {
            anim.SetBool("isAttacking", fighting);
            if (fighting)
                anim.SetBool("isMoving", false);
        }

        Debug.Log(gameObject.name + " SetFighting(" + fighting + ")");
    }

    protected abstract Vector3 GetTargetPosition();
}


