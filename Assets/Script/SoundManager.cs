using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))] //새로 생성한 파일에 AudioSource 같이 붙게..
public class SoundManager : MonoBehaviour
{
    //리소스 폴더에 있는 사운드 클립을 가져와서 로드한 후 재생 시킨다.
    AudioClip BGM; //CD
    AudioSource audioSource; //CD_Player

    private void Start()
    {
        audioSource = GetComponent<AudioSource>(); //시작하자마자 컴포넌트를 가져오겠다
    }
    public void LoadAudioClip(string audioClip)
    {
        //AudioClip BGM = Resources.Load<AudioClip>(""); //""에 이름을 적어주면 //잘 안쓰는 코드긴 한데... 간단하면서, 즉각적인 결과를 볼 수 있음.
        BGM = Resources.Load<AudioClip>(audioClip); //Resources.Load 메모리 올렸는데 뺄 방법이 없음 -> 게임을 깨지 않는 한 계속 차지함
        audioSource.clip = BGM;
    }
    public void PlayAudioClip()//BGM 시작
    {
        audioSource.Play();
    }
    public void StopAudioClip()//BGM 멈추기
    {
        audioSource.Stop();
    }
}
