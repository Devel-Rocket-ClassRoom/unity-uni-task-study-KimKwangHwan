using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
public class BoxAnimationController : MonoBehaviour
{
    public Image boxObject;
    public CanvasGroup boxCanvasGroup;

    public Button startButton;
    public Button resetButton;
    public Button cancelButton;

    private CancellationTokenSource animationCts;
    private Vector2 defaultPosition;
    private Vector2 targetPostion;
    private Vector3 originBoxScale;
    private void Awake()
    {
        defaultPosition = boxObject.rectTransform.anchoredPosition;
        targetPostion = new Vector2(defaultPosition.x + 300f, defaultPosition.y);
        originBoxScale = boxObject.rectTransform.localScale;
        boxCanvasGroup.alpha = 0f;
    }
    private void Start()
    {
        startButton.onClick.AddListener(OnClickStartButton);
        resetButton.onClick.AddListener(OnClickResetButton);
        cancelButton.onClick.AddListener(OnClickCancelButton);
    }

    private async UniTask BoxFadeIn(CancellationToken ct)
    {
        boxCanvasGroup.alpha = 0f;

        float elapsed = 0f;
        float duration = 2f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            boxCanvasGroup.alpha = Mathf.Lerp(0f, 1f, t);

            await UniTask.Yield(cancellationToken: ct);
        }

        boxCanvasGroup.alpha = 1f;
    }
    private async UniTask BoxMove(CancellationToken ct)
    {
        float elapsed = 0f;
        float duration = 2f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            boxObject.rectTransform.anchoredPosition = Vector2.Lerp(defaultPosition, targetPostion, t);
            await UniTask.Yield(cancellationToken: ct);
        }

        boxObject.rectTransform.anchoredPosition = targetPostion;
    }
    private async UniTask BoxScale(CancellationToken ct)
    {
        float elapsed = 0f;
        float duration = 1f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            boxObject.rectTransform.localScale = Vector3.Lerp(originBoxScale, originBoxScale * 2, t);
            await UniTask.Yield(cancellationToken: ct);
        }

        boxObject.rectTransform.localScale = originBoxScale * 2;
    }
    private async UniTask BoxRotate(CancellationToken ct)
    {
        float elapsed = 0f;
        float duration = 2f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float z = Mathf.Lerp(0f, 720f, t);
            //boxObject.rectTransform.localRotation = Quaternion.Lerp(Quaternion.identity, Quaternion.Euler(0f, 0f, 270f), t);
            boxObject.rectTransform.localEulerAngles = new Vector3(0f, 0f, z);
            await UniTask.Yield(cancellationToken: ct);
        }
    }
    private async UniTask BoxAnimation(CancellationToken ct)
    {
        boxObject.rectTransform.anchoredPosition = defaultPosition;
        boxObject.rectTransform.localScale = originBoxScale;
        boxObject.rectTransform.localRotation = Quaternion.identity;
        await BoxFadeIn(ct);
        await BoxMove(ct);
        await BoxScale(ct);
        await BoxRotate(ct);
    }

    private void OnClickStartButton()
    {
        animationCts = new CancellationTokenSource();
        BoxAnimation(animationCts.Token).Forget();
    }
    private void OnClickResetButton()
    {
        animationCts?.Cancel();
        animationCts?.Dispose();
        boxCanvasGroup.alpha = 0f;
    }
    private void OnClickCancelButton()
    {
        animationCts?.Cancel();
        animationCts?.Dispose();
    }
}
