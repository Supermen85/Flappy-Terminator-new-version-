using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Window : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    [SerializeField] private ScoreHandler _scoreHandler;
    [SerializeField] private TextMeshProUGUI _text;

    [SerializeField] private Button _button;
    [SerializeField] private CanvasGroup _canvasGroup;

    private void OnEnable()
    {
        _button.onClick.AddListener(OnButtonClick);
        _scoreHandler.Changed += ChangeScore;
        _gameController.GameStarted += Close;
        _gameController.GameStopped += Open;
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnButtonClick);
        _scoreHandler.Changed -= ChangeScore;
        _gameController.GameStarted -= Close;
        _gameController.GameStopped -= Open;
    }

    private void ChangeScore(int score)
    {
        _text.text = score.ToString();
    }

    private void Close()
    {
        _canvasGroup.alpha = 0;
        _button.interactable = false;
    }

    private void Open()
    {
        _canvasGroup.alpha = 1;
        _button.interactable = true;
    }

    private void OnButtonClick()
    {
        _gameController.Restart();
    }
}
