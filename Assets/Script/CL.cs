using System.Collections; //비주얼 노벨 게임 테스트용 색깔맞추기
using System.Collections.Generic; //2025 - 12 - 19 3주차(금) //12월달 유니티끝.
using UnityEngine;

public static class CL //: MonoBehaviour //Color Logger
{
    private static string Format(string msg, string color) //static? 어느 곳에든 사용하기 위해(타 스크립트에서도 가능)
    {
        var frame = new System.Diagnostics.StackTrace(true).GetFrame(2);
        string fileName = System.IO.Path.GetFileName(frame.GetFileName());
        int line = frame.GetFileLineNumber();
        return $"<color={color}>{msg}</color><color=grey>[{fileName}:{line}</color>";
    }

        public static void L(string msg, string color = "#FFFFFF") => //L : Loge 줄임
            Debug.Log(Format(msg, color));

        public static void I(string msg) => //Info
            Debug.Log(Format(msg, "#00BFFF"));

        public static void W(string msg) =>
            Debug.LogWarning(Format(msg, "yellow")); //Warning 경고

        public static void E(string msg) => //Error
            Debug.LogError(Format(msg, "red"));

        public static void S(string msg) => //Success
            Debug.Log(Format(msg, "lime"));
}       
