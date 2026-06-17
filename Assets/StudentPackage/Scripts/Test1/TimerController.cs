using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;
using TMPro;
using System.Threading;
using System;

public class TimerController : MonoBehaviour
{
    public enum State
    {
        Start,
        Stop
    }
    public TMP_Text timerText;
    public TMP_Text stateText;

    public Button startButton;
    public Button pauseButton;
    public Button resumeButton;
    public Button resetButton;

    public float defaultTime = 10f;
    public float currentTime;

    private CancellationTokenSource timeCts;
    private State currentState;
    private void Awake()
    {
        currentTime = defaultTime;
        currentState = State.Stop;
        stateText.text = "준비";
    }

    private void Start()
    {
        startButton.onClick.AddListener(OnClickStartButton);
        pauseButton.onClick.AddListener(OnClickPauseButton);
        resumeButton.onClick.AddListener(OnClickResumeButton);
        resetButton.onClick.AddListener(OnClickResetButton);
    }

    private async UniTask TimerAsync(CancellationToken cts)
    {
        while (true)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(1f), cancellationToken: cts);
            currentTime -= 1f;
            TimeChange();
        }
    }

    private void OnClickStartButton()
    {
        if (currentState == State.Start)
            return;
        timeCts = new CancellationTokenSource();
        TimerAsync(timeCts.Token).Forget();
        currentState = State.Start;
        stateText.text = "시작";
    }

    private void OnClickPauseButton()
    {
        if (currentState == State.Stop)
            return;
        timeCts?.Cancel();
        timeCts?.Dispose();
        currentState = State.Stop;
        stateText.text = "정지";
    }

    private void OnClickResumeButton()
    {
        if (currentState == State.Start)
            return;
        timeCts = new CancellationTokenSource();
        TimerAsync(timeCts.Token).Forget();
        currentState = State.Start;
        stateText.text = "재개";
    }

    private void OnClickResetButton()
    {
        timeCts?.Cancel();
        timeCts?.Dispose();

        currentState = State.Stop;
        currentTime = defaultTime;
        TimeChange();
        stateText.text = "준비";
    }


    private void TimeChange()
    {
        timerText.text = $"00 : {currentTime:00}";
    }
}
