using DG.Tweening;

using UnityEngine;

public class BlockVisual : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteBlock;
    [SerializeField] private Color hitColor;

    private Ease easeType = Ease.Linear;
    private TrailRenderer trailRenderer;
    private Block block;
    private Color originColor;
    private Tween moveTween;
    private Tween hitTween;
    private void Awake()
    {
        block = GetComponentInParent<Block>();
        trailRenderer = GetComponentInChildren<TrailRenderer>();    
    }

    private void Start()
    {   
        originColor = spriteBlock.color;
        block.OnMoveBlockVisual += Block_OnMoveBlockVisual;
        block.OnGetHitByBlock += Block_OnGetHitByBlock;
    }

    private void Block_OnGetHitByBlock(object sender, System.EventArgs e)
    {
        SoundManager.Instance.PlaySFX(SoundType.HitBlock);

        hitTween?.Kill();
        hitTween = spriteBlock.DOColor(hitColor, 0.3f)
            .OnComplete(() => spriteBlock.DOColor(originColor, 0.5f));
    }

    private void Block_OnMoveBlockVisual(object sender, Block.OnMoveBlockVisualEventArgs e)
    {
        SoundManager.Instance.PlaySFX(SoundType.Button);

        float distance = Vector2.Distance(block.transform.position, e.targetPosition);
        trailRenderer.enabled = distance > 3f;

        moveTween?.Kill();
        moveTween = block.transform
            .DOMove(e.targetPosition, block.GetSpeed())
            .SetSpeedBased()
            .SetEase(easeType)
            .OnComplete(() => block.OnMoveComplete());
        
    }

    private void OnDisable()
    {
        block.OnMoveBlockVisual -= Block_OnMoveBlockVisual;
        block.OnGetHitByBlock -= Block_OnGetHitByBlock;
        moveTween?.Kill();
        hitTween?.Kill();
        DOTween.Kill(spriteBlock);
    }

   
}
