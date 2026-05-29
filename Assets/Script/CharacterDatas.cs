using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "CharacterSprites", menuName = "Scriptable Objects /CharacterSprites")]
public class CharacterDatas : ScriptableObject
{
    public List<CharacterData> characters;
}
