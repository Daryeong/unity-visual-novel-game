using System.Collections; //비주얼 노벨 게임 테스트용
using System.Collections.Generic; //2025 - 12 - 19 3주차(금)
using UnityEngine;

public class Test : MonoBehaviour
{
    
    void Start()
    {
        CL.L("테스트");
        CL.E("에러 테스트다");
        CL.W("경고 테스트다");
        CL.I("정보 테스트다");
        CL.S("성공 테스트다");

        CL.L("테스트다.", "#0000FF"); //@와$ : @ 여러 줄에 걸쳐 string을 적을 수 있다, $ {} 안에 들어간 변수의 내용을 가져올 수 있다
    }
}
