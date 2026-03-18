
using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using static Unity.Collections.AllocatorManager;

public class Block : MonoBehaviour
{
    public static event EventHandler OnDestroyBlock;
    public static event EventHandler OnTapBlock;
    public event EventHandler OnGetHitByBlock;
    public event EventHandler<OnMoveBlockVisualEventArgs> OnMoveBlockVisual;
    public class OnMoveBlockVisualEventArgs : EventArgs {
        public Vector2 targetPosition;
    }

    public enum EscapeDirection { Left, Right, Up, Down };
    [SerializeField] private EscapeDirection escapeDirection;
    [SerializeField] private LayerMask blockLayer;
    private float speed = 10f;

    private BoxCollider2D col;
    private bool isEscaping = false;
    private Vector2 escapeVector;
    private Vector2 targetPosition;

    private void Awake()
    {
        escapeVector = GetEscapeVector();
        col = GetComponent<BoxCollider2D>();
    }
    
    private Vector2 GetEscapeVector()
    {
        switch (escapeDirection)
        {
            case EscapeDirection.Left: return Vector2.left;
            case EscapeDirection.Right: return Vector2.right;
            case EscapeDirection.Up: return Vector2.up;
            case EscapeDirection.Down: return Vector2.down;
            default: return Vector2.right;
        }
    }

    private void OnMouseDown()
    {
        OnTapBlock?.Invoke(this, EventArgs.Empty);
        if (isEscaping) return;
        StartEscape();
    }

    private void StartEscape()
    {
        col.enabled = false;
        RaycastHit2D hit = Physics2D.Raycast(
           transform.position,
           escapeVector,
           20f,
           blockLayer
       );
        col.enabled = true;
        Debug.DrawRay(transform.position, escapeVector * 100f,
                      hit ? Color.red : Color.green, 1f);

        // 1.Hit duoc saw
        if (IsHitSaw(hit)) return;

        if (hit.distance > 0 && hit.distance < col.bounds.size.x)
        {
            //Block bi chan ngay ben canh va khong the di chuyen
            Block hitBlock = hit.collider.GetComponent<Block>();
            hitBlock.OnGetHitByBlock?.Invoke(this, EventArgs.Empty);
            return;
        }
        else
        {
            //Block co the di chuyen
          
            if(hit.collider == null)
            {
                //Khong bi chan
                if (escapeDirection == EscapeDirection.Left || escapeDirection == EscapeDirection.Right)
                {
                    targetPosition = (Vector2)transform.position + escapeVector * 5f;
                }
                else
                {
                    targetPosition = (Vector2)transform.position + escapeVector * 5f;
                }
                    
                isEscaping = true;
                col.enabled = false;
                
            }
            else
            {
                //Bi chan nhung co the di chuyen
                targetPosition = (Vector2)transform.position + escapeVector * (hit.distance - col.bounds.size.x/2 - 0.05f);
            }
            // Goi su kien animation
            //col.enabled = false;
            OnMoveBlockVisual?.Invoke(this, new OnMoveBlockVisualEventArgs
            {
                targetPosition = this.targetPosition
            });

        }
    }

    private bool IsHitSaw(RaycastHit2D hit)
    {
        if (hit.collider == null) return false;

        Saw saw = hit.collider.GetComponent<Saw>();
        if (saw != null)
        {
            targetPosition = (Vector2)transform.position + escapeVector * (hit.distance - col.bounds.size.x / 2 - 0.05f);
            isEscaping = true;
            col.enabled = false;
            OnMoveBlockVisual?.Invoke(this, new OnMoveBlockVisualEventArgs
            {
                targetPosition = this.targetPosition
            });
            
            return true;
        }
        return false;
    }

    public bool HasPath()
    {
        col.enabled = false;
        RaycastHit2D hit = Physics2D.Raycast(
           transform.position,
           escapeVector,
           100f,
           blockLayer
       );
        Debug.DrawRay(transform.position, escapeVector * 100f,
                      hit ? Color.red : Color.green, 1f);
        col.enabled = true;
        
        if(hit.collider != null)
        {
            if(hit.collider.GetComponent<Saw>() != null)
            {
                return true;
            }
        }
        return hit.collider == null || hit.distance > (col.bounds.size.x - 0.2f);
    }
    
    public void OnMoveComplete()
    {
        //Block di chuyen den targer
        if (isEscaping)
        {
            OnDestroyBlock?.Invoke(this, EventArgs.Empty);
            Destroy(gameObject);
        }
        else
        {
            //col.enabled = true;
        }
    }

    public float GetSpeed()
    {
        return this.speed;
    }
}
