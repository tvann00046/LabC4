using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class IntroManager : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    void Start()
    {
        videoPlayer.loopPointReached += OnVideoEnd;
    }

    public void SkipIntro()
    {
        LoadGameplay();
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        LoadGameplay();
    }

    void LoadGameplay()
    {
        SceneManager.LoadScene(1); // GameplayScene
    }
}
