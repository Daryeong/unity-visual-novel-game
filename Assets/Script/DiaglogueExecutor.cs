using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DiaglogueExecutor : MonoBehaviour //대화.exe(실행자, 집행자)
{
    [Header("Data")]
    public Scenario scenario;
    [SerializeField] CharacterDatas characterDatas;

    [Header("UI References")] //UI 넣고
    [SerializeField] Text nameText;
    [SerializeField] Text disscriptionText;
    [SerializeField] GameObject endDialogueSign; //하이어라키의 Endsign
    [SerializeField] Image characterlmage;
    [SerializeField] Image characterlmage01;
    [SerializeField] SoundManager soundManager;


    private Coroutine typingCoroutine;

    public void Start()
    {
        characterlmage.sprite = characterDatas.characters[0].sprites[0];
        StartCoroutine(DialogueCoroutine()); 
    }  
    public IEnumerator DialogueCoroutine() 
        {
        foreach (var dialogue in scenario.dialogues)
        {
            if (typingCoroutine != null) StopCoroutine(typingCoroutine); //다음까지 넘어 갔는데 타이핑이 진행되고 있다면 진행되고 있다면 멈춰달라
           
            nameText.text = dialogue.name;

            if (dialogue.characterType == CharacterType.None || dialogue.faceType == FaceType.None)
            {
                characterlmage.gameObject.SetActive(false);
            }
            else
            {
                characterlmage.gameObject.SetActive(true);
                var character = characterDatas.characters[(int)dialogue.characterType - 1]; //형 변환: int로 형 변환을 한 이유? 해당 값을 불러올 수 있기때문
                characterlmage.sprite = character.sprites[(int)dialogue.faceType - 1];
            }


            if(!string.IsNullOrEmpty(dialogue.BGM)) //BGM 코드 
            {
                if(dialogue.BGM == "Stop"){
                    soundManager.StopAudioClip();
                }
                soundManager.LoadAudioClip(dialogue.BGM);
                soundManager.PlayAudioClip();
            }

            //disscriptionText.text = dialogue.description;
            //yield return <- 취향에 따른 
            typingCoroutine = StartCoroutine(SetTextCoroutine(dialogue)); //변수 담고
            

            yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Space)); //기다렸다가 Key 키보드 입력 <스페이스바> 다음창 넘어감
            yield return new WaitUntil(() => Input.GetKeyUp(KeyCode.Space));
        }
    }
    IEnumerator SetTextCoroutine(Dialogue dialogue) //IEnumerator? 열거
    {
        disscriptionText.text = "";
        endDialogueSign.SetActive(false); //껐다가 endDialogueSign

        foreach (char c in dialogue.description){
            disscriptionText.text += c;
            yield return new WaitForSeconds(0.05f);
        }
        endDialogueSign.SetActive(true); //켜기 텍스트 나온 뒤 endSign 나온다
        typingCoroutine = null; 
    }
}

public enum CharacterType
{
    None,
    CharacterA, //사람1
    CharacterB, //사람2
    CharacterC
}
public enum FaceType //캐릭터 순서 맞게
{
    None,
    Smile,
    Sad,
    Angry
}