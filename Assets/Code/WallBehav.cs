using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class WallBehav : MonoBehaviour
{

    private GameObject wallCont;
    public GameObject platPref;

    public CONST constCode;

    public List<GameObject> plats = new List<GameObject>();
    public List<GameObject> rows = new List<GameObject>();


    public float xStart = 2.1f;
    public float xEnd = -2.4f;
    public float yStart = 16.3f;
    public float nextRow = 1.5f;
    public int platsCount = 28;

    public bool buildNew = false;



    int i = 0;
    int row = 1;
    List<GameObject> platsPerRow = new List<GameObject>();

    // Use this for initialization
    void Start()
    {
        wallCont = this.gameObject;
        buildWall();
        //STARTE ANIMATION
        foreach (GameObject p in plats)
        {
            //p.GetComponent<Animation>().Play("eventX");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (buildNew == true)
        {
            if (constCode.debBo == true)
            {
                Debug.Log("Wand wird neu aufgebaut");
            }
            //LÖSCHT ALLE OBJEKTE AUCH CHILD OBJEKTE EINER REIHE
            foreach (GameObject row in rows)
            {
                Destroy(row);
            }
            //RESETTE ARRAYS
            plats.Clear();
            rows.Clear();
            //ERSTELLT WAND NEU
            buildWall();    
            buildNew = false;
        }
    }



    void buildWall()
    {
        while (i < platsCount)
        {
            //WENN ERSTE PLATTE
            if (i == 0)
            {
            buildNow();
            }
            //VERZÖGERUNG EFFEKT ERZEUGEN
            StartCoroutine(DelayWall());
        }
        //NOCHMAL AUFRUFEN DA LETZTE REIHE SONST FEHLT
        organizeRows(row, platsPerRow);
    }





    IEnumerator DelayWall()
    {
            Debug.Log("Setze Verzögerung ein");
            yield return new WaitForSeconds(5.0f);
            buildNow();
    }

    void buildNow()
    {

        GameObject plat = Instantiate(platPref);
        plat.name = "menuPlat" + (i + 1);
        //WENN ERSTE PLATFORM SETZTE POSITION
        if (i == 0)
        {
            plat.transform.position = new Vector3(xStart, yStart, -1);
        }
        //WENN NICHT SETZE NÄCHSTE POSITION
        else
        {
            //REFERENZ AUF ZULETZT INSTANZIERTE PLATFORM BEKOMMEN
            int previousPlatIndex = plats.Count;
            GameObject previousPlat = plats[previousPlatIndex - 1];
            //SETZTE POSITION DER NEUEN PLATFORM
            Vector3 currentTrans = new Vector3(previousPlat.transform.position.x, previousPlat.transform.position.y, previousPlat.transform.position.z);
            //WENN REIHE VOLL 
            if (currentTrans.x == xEnd)
            {
                if (constCode.debBo == true)
                {
                    //Debug.Log("Reihe voll");
                }
                organizeRows(row, platsPerRow);
                row++;
                //WIEDER AUF ANFANG
                currentTrans.x = xStart;
                //NÄCHSTE REIHE
                currentTrans.y -= nextRow;
                //INHALT LEEREN DA SONST OBJEKTE IM ARRAY NÄCHSTER REIHE AUCH ZUGEWIESEN WERDEN
                platsPerRow.Clear();
            }
            //WENN NICHT VOLL X+1
            else
            {
                currentTrans.x -= nextRow;
            }
            plat.transform.position = currentTrans;
        }
        //SETZE ALS KIND VOM CONTAINER & BEHALTE POSITION BEI
        plat.transform.SetParent(wallCont.transform, true);


        if (constCode.debBo == true)
        {
            //Debug.Log(plat.name + " Position: " + plat.transform.position.ToString());
        }

        i++;
        //SPEICHERE REFERENZ AUF AKTUELLE PLATFORM
        plats.Add(plat);
        //UM REIHEN ZU ORGANISIEREN
        platsPerRow.Add(plat);
    }


    void organizeRows(int row, List<GameObject> platsPerRow)
    {
        //ALLE PLATFORMEN EINER REIHE GRUPPIEREN (ORGANISIEREN)
        GameObject reihe = new GameObject();
        reihe.transform.SetParent(wallCont.transform, true);
        reihe.name = "Reihe" + row;
        foreach (GameObject p in platsPerRow)
        {
            p.transform.SetParent(reihe.transform);
        }
        if (constCode.debBo == true)
        {
            //Debug.Log("Reihe" + row +" erstellt");
        }
        //FÜGE REIHE INS ARRAY EIN (ERLEICHTERT LÖSCHEN DER OBJEKTE)
        rows.Add(reihe);
    }
}
