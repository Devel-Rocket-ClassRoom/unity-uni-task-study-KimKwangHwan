using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResourceBarController : MonoBehaviour
{
    public Slider resource1Slider;
    public TMP_Text resource1Text;
    public Slider resource2Slider;
    public TMP_Text resource2Text;
    public Slider resource3Slider;
    public TMP_Text resource3Text;
    public Slider totalSlider;
    public TMP_Text totalText;

    private CancellationTokenSource loadCts;
    private CancellationTokenSource timeOutCts;
    public Button startButton;
    public Button cancelButton;
    public TMP_Text stateText;

    private float[] progressRatios = new float[3];
    private float[] resourceTargets = new float[3];

    private void Awake()
    {
        resource1Slider.value = 0f;
        resource2Slider.value = 0f;
        resource3Slider.value = 0f;
        totalSlider.value = 0f;
    }

    private void Start()
    {
        startButton.onClick.AddListener(OnClickStartButton);
        cancelButton.onClick.AddListener(OnClickCancelButton);
    }
    private async UniTask LoadData(int index, Slider resourceSlider, TMP_Text resourceText, float resources, CancellationToken ct)
    {
        var progress = Progress.Create<float>(p =>
        {
            resourceSlider.value = p;
            resourceText.text = $"{(p * 100):F2}%";
            progressRatios[index] = p;
            UpdateTotal();
        });
        float startTime = Time.time;
        float amount = 11f;
        float currentAmount = 0f;
        while (currentAmount < resources)
        {
            progress.Report(Mathf.Clamp01(currentAmount / resources));
            currentAmount += (amount * Time.deltaTime);
            await UniTask.Yield(ct);
        }
        progress.Report(1f);
    }

    private async UniTask Load()
    {
        loadCts = new CancellationTokenSource();
        timeOutCts = new CancellationTokenSource();
        var timeoutTimer = timeOutCts.CancelAfterSlim(TimeSpan.FromSeconds(5));
        var linkCts = CancellationTokenSource.CreateLinkedTokenSource(loadCts.Token, timeOutCts.Token);
        try
        {
            resourceTargets[0] = 50f;
            resourceTargets[1] = 40f;
            resourceTargets[2] = 80f;

            await UniTask.WhenAll(LoadData(0, resource1Slider, resource1Text, resourceTargets[0], linkCts.Token), LoadData(1, resource2Slider, resource2Text, resourceTargets[1], linkCts.Token), LoadData(2, resource3Slider, resource3Text, resourceTargets[2], linkCts.Token));
        }
        catch (OperationCanceledException)
        {
            if (timeOutCts.IsCancellationRequested)
                stateText.text = "타임 아웃";
            else if (loadCts.IsCancellationRequested)
                stateText.text = "수동 취소";
        }
        finally
        {
            linkCts.Dispose();
            timeoutTimer.Dispose();
            timeOutCts.Dispose();
            loadCts.Dispose();
        }
    }

    private void UpdateTotal()
    {
        float totalTarget = 0f;
        float totalCurrent = 0f;
        for (int i = 0; i < progressRatios.Length; i++)
        {
            totalTarget += resourceTargets[i];
            totalCurrent += progressRatios[i] * resourceTargets[i];
        }
        totalSlider.value = totalTarget > 0f ? totalCurrent / totalTarget : 0f;
        totalText.text = $"{totalSlider.value * 100:F2}%";
    }

    private void OnClickStartButton()
    {
        Load().Forget();
        stateText.text = "시작";
    }
    private void OnClickCancelButton()
    {
        loadCts?.Cancel();
        loadCts?.Dispose();
    }
}
