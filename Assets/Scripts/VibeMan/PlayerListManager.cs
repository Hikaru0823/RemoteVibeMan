using System.Collections;
using System.Collections.Generic;
using TMPro;
using TMPro.Examples;
using UnityEngine;

public class PlayerListManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup group;
    [SerializeField] private Transform playerContent;
    [SerializeField] private GameObject playerNamePlatePrefab;
    [SerializeField] private bool isFirstEnable;

    public Dictionary<int, PlayerParam> playerNamesList = new();

    public class PlayerParam
    {
        public string Name;
        public GameObject PlayerPlate;
        public TextMeshProUGUI PlayerText;
        public GameObject SendOrReceive;
    }

    void Awake()
    {
        if(isFirstEnable)
        {
            group.alpha = 1;
            group.blocksRaycasts = true;
        }            
        else
        {
            group.alpha = 0;
            group.blocksRaycasts = false;
        }
    }

    public void UpdatePlayerList(PhotonPlayer[] players)
    {
        foreach(var player in players)
        {
            var id = player.ID;
            var name = player.NickName;
            if(playerNamesList.ContainsKey(id))
            {    
                if(playerNamesList[id].Name == name)
                    continue;
                else
                {
                    playerNamesList[id].Name = name;
                }
            }
            else
            {
                var plate = Instantiate(playerNamePlatePrefab, playerContent);
                if(PhotonNetwork.player == player)
                    plate.GetComponent<UnityEngine.UI.Image>().color = Color.green;
                var text = plate.transform.Find("NameText").GetComponent<TextMeshProUGUI>();
                var flag = plate.transform.Find("SendOrReceive").gameObject;
                var param = new PlayerParam();
                param.Name = name;
                param.PlayerPlate = plate;
                param.PlayerText = text;
                param.SendOrReceive = flag;
                playerNamesList.Add(id, param);
            }
            
        }
    }

    public void DestroyNamePlate(int id)
    {
        Destroy(playerNamesList[id].PlayerPlate);
        playerNamesList.Remove(id);
    }

    public void SetFlags(int id, bool isMaster)
    {
        var list = playerNamesList[id];
        list.SendOrReceive.transform.GetChild(0).gameObject.SetActive(isMaster);
        list.SendOrReceive.transform.GetChild(1).gameObject.SetActive(!isMaster);
        list.PlayerText.text = list.Name;
    }

    public void ChangeEnable()
    {
        if(group.alpha == 1)
        {
            group.alpha = 0;
            group.blocksRaycasts = false;
        }
        else
        {
            group.alpha = 1;
            group.blocksRaycasts = true;
        }
    }
}
