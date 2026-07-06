using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// タイトル画面の進行を制御
public class TitleScene : MonoBehaviour
{
    // 次のシーンを読み込み可能な場合はtrue、それ以外はfalse
    bool isLoadable = false;

    Animator animator;
    // AnimatorパラメーターID
    static readonly int outroId = Animator.StringToHash("Outro");

    void Start()
    {
        animator = GetComponent<Animator>();

        StartCoroutine(OnStart());
    }

    // ２秒待機後に次のシーンを読込み可能に
    IEnumerator OnStart()
    {
        yield return new WaitForSeconds(2);
        isLoadable = true;
    }

    // 決定ボタン操作の際に呼び出され、次のシーンを読み込みます。
    public void LoadNextScene()
    {
        if (isLoadable)
        {
            StartCoroutine(OnLoadNextScene());
        }
    }

    IEnumerator OnLoadNextScene()
    {
        // アウトロ アニメーションへ切り替える
        animator.SetTrigger(outroId);
        // アニメーションが終了するまで1秒待機
        yield return new WaitForSeconds(1);
        // 次のシーンを読み込む
        SceneManager.LoadScene("Stage 0");
    }

    // ゲームを終了
    public void ExitGame()
    {
        StartCoroutine(OnExitGame());
    }

    IEnumerator OnExitGame()
    {
        // アウトロ アニメーションへ切り替える
        animator.SetTrigger(outroId);
        // アニメーションが終了するまで1秒待機
        yield return new WaitForSeconds(1);
        // アプリケーションを終了する
        Application.Quit();
    }
}
