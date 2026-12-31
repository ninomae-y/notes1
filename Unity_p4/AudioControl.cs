using UnityEngine;

public class AudioControl : MonoBehaviour
{
    private AudioSource player;
    public AudioClip clip;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GetComponent<AudioSource>();
        //播放器加载音频片段
        player.clip = clip;
        //动态加载音频片段
        player.clip = Resources.Load<AudioClip>("...");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        { 
            //判断当前播放器是否播放中
            if(player.isPlaying)
            {
                //停止
                player.Stop();
            }
            else
            {
                //播放
                player.Play();
                //音量
                player.volume = 0.3f;
            }
        }
        //最少两种类型以上的声音，音乐、音效
        //播放一个声音音效
        if (Input.GetMouseButtonDown(1))
        {
            //加载音效
            AudioClip clip = Resources.Load<AudioClip>("Fire");
            //播放音效
            player.PlayOneShot(clip);
        }
    }
}
