using UnityEngine;
using UnityEngine.Events;

// ステージ画面のイントロ シーケンスを制御します。
public class StageIntroUI : MonoBehaviour
{
    // ステージが開始されたときに発生する UnityEvent を取得または設定します。
    public UnityEvent OnPlayGame => onPlayGame;
    [SerializeField]
    private UnityEvent onPlayGame = null;

    // StageIntro アニメーション内のイベントから呼び出されます。
    public void OnPlayGameEvent()
    {
        OnPlayGame.Invoke();
    }
}
