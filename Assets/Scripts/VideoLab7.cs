using UnityEngine;
using UnityEngine.Video;

public class VideoLab7 : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject endUI; // UI hiện khi video kết thúc

    void Start()
    {
        // Đăng ký event
        videoPlayer.prepareCompleted += OnVideoPrepared;
        videoPlayer.loopPointReached += OnVideoEnd;

        if (endUI != null)
            endUI.SetActive(false);
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        Debug.Log("Video đã sẵn sàng!");
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        Debug.Log("Video đã kết thúc!");

        if (endUI != null)
            endUI.SetActive(true);
    }
}
