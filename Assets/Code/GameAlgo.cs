using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GameAlgo : MonoBehaviour {

    public GameObject menu;
    public GameObject[] Levels;
    public int gameState = 0;
    private bool gameStateChanged;

    private Dictionary<int, GameObject> dLevels = new Dictionary<int, GameObject>();

    public CONST constCode;

	// Use this for initialization
     void Start()
    {
        initializeGame();

        //BEIM START SCHAUEN WAS ZULETZT GELADEN WAR
        //NUR WENN GAME NICHT GESCHLOSSEN WURDE
        if (PlayerPrefs.GetInt("gameState") != 0)
        {
            gameState = PlayerPrefs.GetInt("gameState");
            gameStateChanged = true;
            if (constCode.debBo == true)
            {
                Debug.Log("Gamestate wird geladen");
            }
        }
        else
        {
            if (constCode.debBo == true)
            {
                Debug.Log("Kein GameState vorhanden.");
            }
        }
    }
	
	
	// Update is called once per frame
	void Update () {
        //WENN MENÜ ODER EIN LEVEL AKTIV WIRD
	if(gameStateChanged == true)
    {
        //ITERIERE ÜBER LEVELS UND SETZTE RELATIV ZUM GAMESTATE
        foreach(KeyValuePair<int, GameObject> lvl in dLevels)
        {
            //LADE LEVEL WENN GAMESTATE ÜBEREINSTIMMT
            if (lvl.Key == gameState)
            {
                lvl.Value.SetActive(true);
                if (constCode.debBo == true)
                {
                    Debug.Log("Level "+lvl.Value.name+" wurde geladen.");
                }
            }
            //WENN NICHT DEAKTIVIERE
            else
            {
                lvl.Value.SetActive(false);
            }
        }
        //VERHINDERE LOOP
        gameStateChanged = false;
    }

	}

    void initializeGame() {
        if (constCode.debBo == true)
        {
            Debug.Log("Spiel wird initialisiert.");
        }
        //LEVELS INS ARRAY HINZUFÜGEN
        dLevels.Add(0, Levels[0]);
    }
}
