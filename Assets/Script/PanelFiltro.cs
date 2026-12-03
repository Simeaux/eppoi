using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PanelFiltro : MonoBehaviour
{
    public Text txtSearch_Placeholder;

    void Start()
    {
        //var _lingua_selezionata = PlayerPrefs.GetInt("lingua_selezionata");
        txtSearch_Placeholder.text = PlayerPrefs.GetInt("lingua_selezionata") == 1 ? "Cerca in questa pagina" : "Search this page";

    }


}
