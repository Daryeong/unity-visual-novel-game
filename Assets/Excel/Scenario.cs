using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExcelAsset]
public class Scenario : ScriptableObject
{
	public List<Dialogue> dialogues; // Replace 'EntityType' to an actual type that is serializable.

}
[System.Serializable]
public class Dialogue
{
    //[Multiline(5)] //대사 적는 공간이 넓어짐

    public string name; //이름 정보(이름 창)
    public string description; //설명(대사 창)
    public CharacterType characterType; //어떤 캐릭
    public FaceType faceType;  //어떤 표정
    public string BGM; //브금
    public CharacterType characterType01; //어떤 캐릭
    public FaceType faceType01;  //어떤 표정
}
