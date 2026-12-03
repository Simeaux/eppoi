using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using TMPro;
using TS.PageSlider.Demo;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore;
using UnityEngine.UI;
//using UnityEngine.UIElements;
using static ARLocation.MapboxRoutes.SampleProject.ArMenuController;
using static DBClass;

public class DetailPOIManager : MonoBehaviour, IPointerClickHandler
{

    public Canvas DetailPOI;
    public Text ID_selected;
    public UnityEngine.UI.Button portami_la;
    public POIData Pois;
    //public GameObject PanelDownOfPanlMap;

    public bool _from_search_filter = false;

    public GameObject PanelMAP;


    private double _latitudine_scelta;
    private double _longitudine_scelta;
    private PERCORSO _percorso_associato;
    private DBClass _DBClass;
    private int _lingua_selezionata = 1;
    private Color lightgray = new Color(0.8f, 0.8f, 0.8f, 1.0f);


    private ScrollRect scrollRectItinerario;
    private RectTransform contentOriginale;
    private GameObject contenitoreItinerarioUI;
    private TMP_Text testoDescrizioniItinerario;

    private void Start()
    {
        _DBClass = GameObject.FindWithTag("SQLite").GetComponent<DBClass>();
        _lingua_selezionata = PlayerPrefs.GetInt("lingua_selezionata");
    }
    private void OnDisable()
    {
        Pois.immagine.gameObject.SetActive(true);
        Pois.scrollview_list_img.Clear();
        Pois.scrollview.transform.localPosition = new Vector3(0, 0, 0);
        /*
        if (assetTemporaneo != null)
        {
            // Fondamentale: Distruggi l'asset per non saturare la RAM
            Destroy(assetTemporaneo);
        }
        */
    }
    private class DettaglioItinerario
    {
        public string label;
        public string value;
    }
    public void OpenDetailAtID(string _ID, bool from_search_filter, bool from_comune, int tipo = 3)
    {
        _lingua_selezionata = PlayerPrefs.GetInt("lingua_selezionata");

        Pois.scrollview_list_img.Clear();

        if (GameObject.FindObjectOfType<GestioneTab>() != null)
        {
            GameObject.FindObjectOfType<GestioneTab>().selectes_btn_index(0);
        }
        if (GameObject.FindObjectOfType<ItinerariEventiPOI_AttaccatiAlComune>() != null)
            GameObject.FindObjectOfType<ItinerariEventiPOI_AttaccatiAlComune>().BtnIDescrizioneClicked();
        _DBClass = GameObject.FindWithTag("SQLite").GetComponent<DBClass>();

        _from_search_filter = from_search_filter;
        //Debug.Log($"Arrivo qui con id: {ID} tipo: {tipo}");
        if (PlayerPrefs.GetInt("show_grid_poi") == 2)
            PlayerPrefs.SetInt("show_grid_poi", 1);


        // Disattiva la mappa senza ricrearla
        if (PanelMAP != null)
            PanelMAP.SetActive(false);

        if (!DetailPOI.enabled || from_comune)
        {
            if (_ID != "")
            {
                Pois.descrizione.text = string.Empty;
                Pois.scrollview_list_img.gameObject.SetActive(true);
                string _tipo_visualizzato = "";
                if (tipo == 3)
                    _tipo_visualizzato = _lingua_selezionata == 1 ? "PUNTO DI INTERESSE" : "POINT OF INTEREST";
                else if (tipo == 1)
                    _tipo_visualizzato = _lingua_selezionata == 1 ? "ITINERARIO" : "Itinerary";
                else if (tipo == 2)
                    _tipo_visualizzato = _lingua_selezionata == 1 ? "EVENTO" : "Event";
                //POI
                if (tipo == 3)
                {
                    // Nasconde il pannello dei dettagli specifici dell'itinerario
                    if (Pois.dettaglioItinerario != null)
                        Pois.dettaglioItinerario.SetActive(false);

                    // Rimuove gli elementi UI creati per l'itinerario
                    if (contenitoreItinerarioUI != null)
                    {
                        Transform content = contenitoreItinerarioUI.transform;

                        string[] elementiDaRimuovere =
                        {
            "IntroduzioneItinerario",
            "CardTappeItinerario"
        };

                        foreach (string nomeElemento in elementiDaRimuovere)
                        {
                            Transform elemento = content.Find(nomeElemento);

                            if (elemento != null)
                            {
                                elemento.gameObject.SetActive(false);
                                Destroy(elemento.gameObject);
                            }
                        }
                    }

                    long lID;
                    if (long.TryParse(_ID, out lID))
                    {
                        List<POI> _POI = _DBClass.getPOI(lID, null, null, 0, null, null, true);
                        if (Pois.dettaglioItinerario != null)
                            Pois.dettaglioItinerario.SetActive(false);
                        if (Pois.Btn_percorso_associato != null)
                            Pois.Btn_percorso_associato.gameObject.SetActive(false);
                        foreach (DBClass.POI _p in _POI)
                        {
                            if (_p != null)
                            {

                                ID_selected.text = _ID;
                                DetailPOI.enabled = true;
                                if (portami_la != null)
                                    portami_la.gameObject.SetActive(true);
                                //if (PanelDownOfPanlMap != null)
                                //    PanelDownOfPanlMap.SetActive(false);

                                Pois.immagine.gameObject.SetActive(true);
                                float _dimensione_foto = 1240;
                                if (_p._images != null && _p._images.Count > 0)
                                {
                                    Pois.descrizione.text = "\n\n\n\n\n\n\n\n\n\n";

                                    Debug.Log($"foto da visualizzare {_p._images.Count}");
                                    int _i = 0;
                                    foreach (var _img in _p._images)
                                    {

                                        var goApp = Instantiate(Pois.immagine);
                                        goApp.gameObject.SetActive(true);
                                        var pos = Pois.immagine.transform.position;
                                        goApp.transform.position = new Vector3(0 + (_dimensione_foto * _i), -400, pos.z);
                                        goApp.transform.localScale = new Vector3(1, 1, 1);
                                        //descrizione dell'immagine
                                        if (!string.IsNullOrEmpty(_img.descrizione) && goApp.GetComponentsInChildren<Text>() != null)
                                        {
                                            foreach (var aptext in goApp.GetComponentsInChildren<Text>())
                                            {
                                                if (aptext.name == "descrizione")
                                                    aptext.text = _img.descrizione;
                                                if (aptext.name == "count" && _p._images.Count > 1)
                                                    aptext.text = (_i + 1) + "/" + _p._images.Count;
                                            }
                                        }
                                        goApp._Image = _DBClass.getSpriteFromByteArray(_img.image);

                                        Pois.scrollview_list_img.AddPage((RectTransform)goApp.transform);
                                        _i++;
                                    }
                                    //float delta = 0;
                                    //if(_i > 1)
                                    //    delta = (_dimensione_foto * (_i - 1));
                                    //Pois.content_list_img.GetComponent<RectTransform>().sizeDelta = new Vector2(delta, 0);
                                    Pois.immagine.gameObject.SetActive(false);



                                    var _panelLink = Pois.scrollview_list_img.gameObject.transform.Find("PanelLink");
                                    if (_panelLink != null)
                                    {
                                        _panelLink.gameObject.SetActive(true);
                                        RectTransform rect = _panelLink.GetComponent<RectTransform>();

                                        if (rect != null)
                                        {
                                            rect.anchoredPosition = new Vector2(0, -430f);
                                        }
                                    }
                                    var _panelItinerario = Pois.scrollview_list_img.gameObject.transform.Find("PanelItinerario");
                                    if (_panelItinerario != null)
                                        _panelItinerario.gameObject.SetActive(false);
                                    var _panelComune = Pois.scrollview_list_img.gameObject.transform.Find("PanelComune");
                                    if (_panelComune != null)
                                        _panelComune.gameObject.SetActive(false);


                                    Pois.scrollview_list_img.transform.SetParent(Pois.descrizione.transform, false);


                                }
                                else
                                {
                                    //var texture = Resources.Load<Texture2D>("Foto/no_images");
                                    //texture.Apply();
                                    //Pois.immagine._Image = Sprite.Create(texture, new Rect(0.0f, 0.0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100.0f);
                                    //Pois.content_list_img.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 0);
                                    //Pois.scrollview_list_img.transform.SetParent(Pois.descrizione.transform, false);
                                    Pois.scrollview_list_img.gameObject.SetActive(false);
                                }
                                //Location loc = new Location(_p.latitudine, _p.longitudine);
                                if (Pois.name != null)
                                    Pois.name.text = _p.nome;
                                if (Pois.nameComune != null)
                                {
                                    Pois.nameComune.text = $"{_p.comune} - {_tipo_visualizzato}";
                                }
                                if (Pois.tipo != null)
                                    Pois.tipo.text = _p.tipo_list_descrizione();
                                if (Pois.descrizione != null)
                                {
                                    var breve = _DBClass.pulisciHTML(_p.descrizione_breve());
                                    var lunga = _DBClass.pulisciHTML(_p.descrizione());
                                    if (!string.IsNullOrEmpty(breve))
                                        Pois.descrizione.text += $"<i>{breve}</i>\n\n\n\n";
                                    if (!string.IsNullOrEmpty(lunga))
                                        Pois.descrizione.text += lunga;
                                }
                                Pois.img_webpage.color = Color.black;
                                Pois.img_facebook.color = Color.black;
                                Pois.img_instagramm.color = Color.black;
                                Pois.img_telefono.color = Color.black;
                                Pois.img_mail.color = Color.black;

                                Pois.webpage.enabled = true;
                                Pois.facebook.enabled = true;
                                Pois.instagramm.enabled = true;
                                Pois.telefono.enabled = true;
                                Pois.mail.enabled = true;


                                if (!string.IsNullOrEmpty(_p.webPage))
                                    Pois.webpage.text = _p.webPage;
                                else
                                {
                                    Pois.webpage.text = string.Empty;
                                    Pois.img_webpage.color = lightgray;
                                    Pois.webpage.enabled = false;
                                }
                                if (!string.IsNullOrEmpty(_p.facebook))
                                    Pois.facebook.text = _p.facebook;
                                else
                                {
                                    Pois.facebook.text = string.Empty;
                                    Pois.img_facebook.color = lightgray;
                                    Pois.facebook.enabled = false;
                                }
                                if (!string.IsNullOrEmpty(_p.instagram))
                                    Pois.instagramm.text = _p.instagram;
                                else
                                {
                                    Pois.instagramm.text = string.Empty;
                                    Pois.img_instagramm.color = lightgray;
                                    Pois.instagramm.enabled = false;
                                }
                                if (!string.IsNullOrEmpty(_p.telefono))
                                    Pois.telefono.text = _p.telefono;
                                else
                                {
                                    Pois.telefono.text = string.Empty;
                                    Pois.img_telefono.color = lightgray;
                                    Pois.telefono.enabled = false;
                                }
                                if (!string.IsNullOrEmpty(_p.mail))
                                    Pois.mail.text = _p.mail;
                                else
                                {
                                    Pois.mail.text = string.Empty;
                                    Pois.img_mail.color = lightgray;
                                    Pois.mail.enabled = false;
                                }
                                foreach (var _poixtappe in _DBClass.getPOIXTAPPE(null, _p.ID, null))
                                {
                                    var ListTappexPercorsi = _DBClass.getTAPPEXPERCORSI(null, _poixtappe.tappa_id);

                                    if (Pois.percorso_associato != null || (ListTappexPercorsi != null && ListTappexPercorsi.Count > 0))
                                    {

                                        if (_p.percorsi_associati)
                                        {
                                            Debug.Log("percorso associato tramite GetPERCORSO");
                                            List<PERCORSO> _PERCORSOList = _DBClass.GetPERCORSO(null, lID);
                                            if (_PERCORSOList != null && _PERCORSOList.Count > 0)
                                            {
                                                _percorso_associato = _PERCORSOList[0];
                                            }
                                        }
                                        else if (ListTappexPercorsi.Count > 0)
                                        {
                                            Debug.Log("percorso associato tramite getPOIXTAPPE e getTAPPEXPERCORSI");
                                            var _percorso = _DBClass.GetPERCORSO(ListTappexPercorsi[0].percorso_id);
                                            if (_percorso != null && _percorso.Count > 0)
                                                _percorso_associato = _percorso[0];
                                        }
                                        else
                                        {
                                            Debug.Log("percorso non associato 2");
                                        }
                                    }
                                    else
                                    {
                                        Debug.Log("percorso non associato 1");
                                    }
                                }
                                _latitudine_scelta = _p.longitudine;
                                _longitudine_scelta = _p.latitudine;
                                DetailPOI.gameObject.SetActive(true);
                                var ap = Pois.scrollview.GetComponent<RectTransform>().offsetMin;
                                ap.y = 208;
                                Pois.scrollview.GetComponent<RectTransform>().offsetMin = ap;
                                Canvas.ForceUpdateCanvases();

                                ScrollRect sr = Pois.scrollview.GetComponent<ScrollRect>();
                                if (sr != null)
                                    sr.verticalNormalizedPosition = 1f;


                            }
                        }
                    }
                }
                else if (tipo == 1)
                {
                    Pois.descrizione.text = string.Empty;
                    long ID = long.Parse(_ID);
                    var _pxtList = _DBClass.getPOIXTAPPE(null, null, null, ID);
                    var _poiList = _DBClass.getPOI(null, null, null, 0, null, null, true, null, ID);
                    List<PERCORSO> _PERCORSO = _DBClass.GetPERCORSO(ID, null, null, null, null, null, null, true);
                    List<Texture2D> _arr_app_img = new List<Texture2D>();

                    int _numero_immagine = 0;

                    string testoIntroduzione = "\n\n\n\n\n";

                    foreach (DBClass.PERCORSO _p in _PERCORSO)
                    {
                        if (_p != null)
                        {
                            //Pois.descrizione.text += "\n\n\n\n\n";

                            ID_selected.text = _ID;
                            DetailPOI.enabled = true;
                            if (portami_la != null)
                                portami_la.gameObject.SetActive(true);
                            //if (PanelDownOfPanlMap != null)
                            //    PanelDownOfPanlMap.SetActive(false);

                            Pois.immagine.gameObject.SetActive(true);

                            float _dimensione_foto = 1240;
                            if (_p.Listimages != null && _p.Listimages.Count > 0)
                            {

                                //Pois.descrizione.text += "\n\n\n\n\n\n";


                                Debug.Log($"foto da visualizzare {_p.Listimages.Count}");
                                int _i = 0;
                                foreach (var _img in _p.Listimages)
                                {

                                    var goApp = Instantiate(Pois.immagine);
                                    goApp.gameObject.SetActive(true);
                                    var pos = Pois.immagine.transform.position;
                                    goApp.transform.position = new Vector3(0 + (_dimensione_foto * _i), -400, pos.z);
                                    goApp.transform.localScale = new Vector3(1, 1, 1);
                                    //descrizione dell'immagine
                                    if (!string.IsNullOrEmpty(_img.descrizione) && goApp.GetComponentsInChildren<Text>() != null)
                                    {
                                        foreach (var aptext in goApp.GetComponentsInChildren<Text>())
                                        {
                                            if (aptext.name == "descrizione")
                                                aptext.text = _img.descrizione;
                                            if (aptext.name == "count" && _p.Listimages.Count > 1)
                                                aptext.text = (_i + 1) + "/" + _p.Listimages.Count;
                                        }
                                    }
                                    //goApp.transform.SetParent(Pois.content_list_img.transform, false);
                                    goApp._Image = _DBClass.getSpriteFromByteArray(_img.image);
                                    Pois.scrollview_list_img.AddPage((RectTransform)goApp.transform);

                                    var _panelLink = Pois.scrollview_list_img.gameObject.transform.Find("PanelLink");
                                    if (_panelLink != null)
                                        _panelLink.gameObject.SetActive(false);
                                    var _panelItinerario = Pois.scrollview_list_img.gameObject.transform.Find("PanelItinerario");
                                    if (_panelItinerario != null)
                                    {
                                        _panelItinerario.gameObject.SetActive(true);

                                        RectTransform rect =
                                            _panelItinerario.GetComponent<RectTransform>();

                                        if (rect != null)
                                        {
                                            float altezzaPannello = rect.rect.height;

                                            // Ancora il pannello al bordo inferiore del PageSlider
                                            rect.anchorMin = new Vector2(0f, 0f);
                                            rect.anchorMax = new Vector2(1f, 0f);
                                            rect.pivot = new Vector2(0.5f, 1f);

                                            rect.anchoredPosition = Vector2.zero;
                                            rect.sizeDelta = new Vector2(0f, altezzaPannello);
                                        }
                                        var _oggettiItinerario = _panelItinerario.gameObject.transform.Find("distanza");
                                        if (_p.lunghezza != null && !string.IsNullOrEmpty(_p.lunghezza))
                                        {
                                            if (_oggettiItinerario != null)
                                            {
                                                _oggettiItinerario.gameObject.SetActive(true);
                                                Text _textDistanza = _oggettiItinerario.gameObject.transform.Find("Titolo").GetComponent<Text>();
                                                if (_textDistanza != null)
                                                    _textDistanza.text = _p.lunghezza;
                                            }
                                        }
                                        else
                                        {
                                            if (_oggettiItinerario != null)
                                                _oggettiItinerario.gameObject.SetActive(false);
                                        }
                                        _oggettiItinerario = _panelItinerario.gameObject.transform.Find("dislivello");
                                        if (_p.dislivello != null && !string.IsNullOrEmpty(_p.dislivello))
                                        {

                                            if (_oggettiItinerario != null)
                                            {
                                                _oggettiItinerario.gameObject.SetActive(true);
                                                Text _textDislivello = _oggettiItinerario.gameObject.transform.Find("Titolo").GetComponent<Text>();
                                                if (_textDislivello != null)
                                                    _textDislivello.text = _p.dislivello;
                                            }
                                        }
                                        else
                                        {
                                            if (_oggettiItinerario != null)
                                                _oggettiItinerario.gameObject.SetActive(false);
                                        }
                                        _oggettiItinerario = _panelItinerario.gameObject.transform.Find("tipo");
                                        if (_oggettiItinerario != null)
                                            _oggettiItinerario.gameObject.SetActive(false);
                                        if (_p.tipo_percorso != null && !string.IsNullOrEmpty(_p.tipo_percorso))
                                        {
                                            if (_oggettiItinerario != null)
                                            {
                                                UnityEngine.UI.Image _img_ = _oggettiItinerario.gameObject.transform.Find("Icona").GetComponent<UnityEngine.UI.Image>();
                                                if (_img_ != null)
                                                {
                                                    IconaPerTipo(_p.tipo_percorso, _img_);
                                                    _oggettiItinerario.gameObject.SetActive(true);
                                                }
                                            }
                                        }
                                        _oggettiItinerario = _panelItinerario.gameObject.transform.Find("tecnologia");
                                        if (_oggettiItinerario != null)
                                            _oggettiItinerario.gameObject.SetActive(false);
                                        if (_p.tipo_navigazione != null && !string.IsNullOrEmpty(_p.tipo_navigazione))
                                        {
                                            if (_oggettiItinerario != null)
                                            {
                                                UnityEngine.UI.Image _img_ = _oggettiItinerario.gameObject.transform.Find("Icona").GetComponent<UnityEngine.UI.Image>();
                                                if (_img_ != null)
                                                {
                                                    IconaPerTipo(_p.tipo_navigazione, _img_);
                                                    _oggettiItinerario.gameObject.SetActive(true);
                                                }
                                            }
                                        }
                                        _oggettiItinerario = _panelItinerario.gameObject.transform.Find("difficolta");
                                        if (_oggettiItinerario != null)
                                            _oggettiItinerario.gameObject.SetActive(false);
                                        if (_p.accessibilita != null && !string.IsNullOrEmpty(_p.accessibilita))
                                        {
                                            if (_oggettiItinerario != null)
                                            {
                                                Text _txt_ = _oggettiItinerario.gameObject.transform.Find("Titolo").GetComponent<Text>();
                                                if (_txt_ != null)
                                                {
                                                    _txt_.text = _p.accessibilita;
                                                    _oggettiItinerario.gameObject.SetActive(true);
                                                }
                                            }
                                        }
                                    }
                                    var _panelComune = Pois.scrollview_list_img.gameObject.transform.Find("PanelComune");
                                    if (_panelComune != null)
                                        _panelComune.gameObject.SetActive(false);

                                    _i++;
                                }
                                //float delta = 0;
                                //if (_i > 1)
                                //    delta = (_dimensione_foto * (_i - 1));
                                //Pois.content_list_img.GetComponent<RectTransform>().sizeDelta = new Vector2(delta, 0);
                                Pois.immagine.gameObject.SetActive(false);
                                Pois.scrollview_list_img.transform.SetParent(Pois.descrizione.transform, false);
                            }
                            else
                            {
                                //var texture = Resources.Load<Texture2D>("Foto/no_images");
                                //texture.Apply();
                                //Pois.immagine._Image = Sprite.Create(texture, new Rect(0.0f, 0.0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100.0f);
                                //Pois.content_list_img.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 0);
                                //Pois.scrollview_list_img.transform.SetParent(Pois.descrizione.transform, false);
                                Pois.scrollview_list_img.gameObject.SetActive(false);
                            }


                            //Location loc = new Location(_p.latitudine, _p.longitudine);
                            Pois.name.text = _p.nome_percorso;

                            Pois.nameComune.text = "";
                            Pois.tipo.text = _lingua_selezionata == 1 ? "Itinerario" : "Itinerary";



                            if (_p.descrizione != null && _p.descrizione.Count > 0)
                                testoIntroduzione += _p.descrizione[0].descrizione;
                            testoIntroduzione += "\n";
                            // Riepilogo tappe: verrà costruito con elementi UI
                            bool tappe = false;
                            List<(int ordine, string nome)> elencoTappe = new List<(int, string)>();

                            foreach (var txp in _DBClass.getTAPPEXPERCORSI(null, null, _p.id))
                            {
                                foreach (var _t in _DBClass.getTAPPE(_lingua_selezionata, txp.tappa_id))
                                {
                                    elencoTappe.Add((txp.ordine, _t.nome_tappa));
                                }
                            }
                            int unicode = 9312;
                            foreach (var txp in _DBClass.getTAPPEXPERCORSI(null, null, _p.id))
                            {
                                foreach (var _t in _DBClass.getTAPPE(_lingua_selezionata, txp.tappa_id))
                                {
                                    Pois.descrizione.text +=
                                        "<link=ancora_tappa_" + txp.ordine + ">" +
                                        "<br><b><size=120%>\\u" + unicode.ToString("X") +
                                        "</size><color=#E8531E>" + _t.nome_tappa +
                                        "</color></b></link>\n";
                                    unicode++;
                                    if (_t.tappe_text != null && _t.tappe_text.Count > 0)
                                    {
                                        tappe = true;
                                        TAPPE_TEXT _tt = _t.tappe_text[0];
                                        if (!string.IsNullOrEmpty(_tt.descrizione_breve))
                                            Pois.descrizione.text += "<i>" + _DBClass.pulisciHTML(_tt.descrizione_breve) + "</i>" + "\n\n";
                                        if (!string.IsNullOrEmpty(_tt.descrizione))
                                            Pois.descrizione.text += _DBClass.pulisciHTML(_tt.descrizione) + "\n\n";
                                        _dimensione_foto = 1240;
                                        foreach (var _pxt in _pxtList.FindAll(p => p.tappa_id == txp.tappa_id))
                                        {
                                            foreach (var _poi in _poiList.FindAll(p => p.ID == _pxt.poi_id))
                                            {
                                                if (!string.IsNullOrEmpty(_poi.nome))
                                                {
                                                    Pois.descrizione.text += "<br><link=poi_" + _poi.ID + "><sprite name=\"poi\"><color=#E8531E><b>" + _poi.nome + "</b></color></link><br>";
                                                    // Aggiungo lo sprite per l'immagine del poi
                                                    if (_poi._images != null && _poi._images.Count > 0)
                                                        Pois.descrizione.text += "<size=500><align=center><sprite name=\"img_" + _numero_immagine + "\"></align></size>";
                                                    /*
                                                    Su Espressa richiesta di PAolo ho tolto le descrizini dei POI
                                                                                                        if (!string.IsNullOrEmpty(_poi.descrizione_breve()))
                                                                                                            Pois.descrizione.text += "<i>" + _poi.descrizione_breve() + "</i>" + "\n";
                                                                                                        if (!string.IsNullOrEmpty(_poi.descrizione()))
                                                                                                        {
                                                                                                            Pois.descrizione.text += "<link=" + _poi.ID + "><color=#0000EE>[Altro]</color></link>";
                                                                                                            link++;
                                                                                                            Pois.descrizione.text += "<size=0% id=" + _poi.ID + ">\n" + _poi.descrizione() + "</size>\n\n";
                                                                                                        }
                                                    */
                                                    /// immagine poi
                                                    if (_poi._images != null && _poi._images.Count > 0)
                                                    {
                                                        Vector2 size = Pois.descrizione.GetRenderedValues(false);
                                                        //Pois.descrizione.text += "\n\n\n\n\n\n\n";

                                                        Debug.Log($"foto da visualizzare {_poi._images.Count}");
                                                        int _i = 0;
                                                        foreach (var _img in _poi._images)
                                                        {
                                                            if (_i == 0)
                                                            {
                                                                Sprite s = _DBClass.getSpriteFromByteArray(_img.image);

                                                                Texture2D tex = new Texture2D(2, 2);
                                                                tex.LoadImage(_img.image); // Converte i byte in immagine
                                                                tex.name = "img_" + _numero_immagine;
                                                                _arr_app_img.Add(tex);
                                                                /*


                                                                                                                                // 1. Crea l'istanza dell'asset
                                                                                                                                TMP_SpriteAsset spriteAsset = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
                                                                spriteAsset.spriteSheet = s.texture;

                                                                // 2. Configura il materiale
                                                                Shader shader = Shader.Find("TextMeshPro/Sprite");
                                                                spriteAsset.material = new Material(shader);
                                                                spriteAsset.material.mainTexture = s.texture;

                                                                // 3. Popola la lista degli sprite
                                                                spriteAsset.spriteInfoList = new List<TMP_Sprite>();
                                                                //for (int i = 0; i < sprites.Length; i++)
                                                                //{
                                                                TMP_Sprite tmpSprite = new TMP_Sprite();
                                                                tmpSprite.id = (int)_poi.ID;
                                                                tmpSprite.name = "img_" + _numero_immagine;
                                                                tmpSprite.sprite = s;
                                                                // Altri parametri come x, y, width, height ricavati dalla textureRect
                                                                spriteAsset.spriteInfoList.Add(tmpSprite);
                                                                //}

                                                                // 4. Fondamentale: Aggiorna le tabelle interne per rendere gli sprite "trovabili"
                                                                spriteAsset.UpdateLookupTables();

                                                                // Se sei in Editor, salvalo su disco
                                                                //#if UNITY_EDITOR
                                                                AssetDatabase.CreateAsset(spriteAsset, "Assets/MyNewSpriteAsset.asset");
                                                                //#endif
                                                                */
                                                            }
                                                            _i++;
                                                        }
                                                        //float delta = 0;
                                                        //if(_i > 1)
                                                        //    delta = (_dimensione_foto * (_i - 1));
                                                        //Pois.content_list_img.GetComponent<RectTransform>().sizeDelta = new Vector2(delta, 0);
                                                        //Pois.immagine.gameObject.SetActive(false);
                                                        //Pois.scrollview_list_img.transform.SetParent(Pois.descrizione.transform, false);


                                                    }
                                                    /// end immagine poi
                                                    _numero_immagine++;




                                                }
                                            }
                                        }
                                    }
                                }
                            }

                            if (tappe)
                                Pois.descrizione.text += "\n\n\n\n.";

                            Pois.descrizione.text = _DBClass.pulisciHTML(Pois.descrizione.text);

                            PreparaLayoutItinerarioUI();

                            CreaIntroduzioneItinerarioUI(testoIntroduzione);

                            CreaCardTappeUI(elencoTappe);

                            Texture2D texturePunti = Resources.Load<Texture2D>("Icone/punti di interesse nero");
                            texturePunti.name = "poi";
                            _arr_app_img.Add(texturePunti);

                            BuildSpriteAssetFromDB(_arr_app_img, Pois.descrizione);



                            Pois.img_webpage.color = Color.white;
                            Pois.img_facebook.color = Color.white;
                            Pois.img_instagramm.color = Color.white;
                            Pois.img_telefono.color = Color.white;
                            Pois.img_mail.color = Color.white;

                            Pois.webpage.enabled = true;
                            Pois.facebook.enabled = true;
                            Pois.instagramm.enabled = true;
                            Pois.telefono.enabled = true;
                            Pois.mail.enabled = true;


                            /*if (!string.IsNullOrEmpty(_p.webPage))
                                Pois.webpage.text = _p.webPage;
                            else
                            {*/
                            Pois.webpage.text = string.Empty;
                            Pois.img_webpage.color = lightgray;
                            Pois.webpage.enabled = false;
                            /*}
                            if (!string.IsNullOrEmpty(_p.facebook))
                                Pois.facebook.text = _p.facebook;
                            else
                            {*/
                            Pois.facebook.text = string.Empty;
                            Pois.img_facebook.color = lightgray;
                            Pois.facebook.enabled = false;
                            /*}
                            if (!string.IsNullOrEmpty(_p.instagram))
                                Pois.instagramm.text = _p.instagram;
                            else
                            {*/
                            Pois.instagramm.text = string.Empty;
                            Pois.img_instagramm.color = lightgray;
                            Pois.instagramm.enabled = false;
                            /*}
                            if (!string.IsNullOrEmpty(_p.telefono))
                                Pois.telefono.text = _p.telefono;
                            else
                            {*/
                            Pois.telefono.text = string.Empty;
                            Pois.img_telefono.color = lightgray;
                            Pois.telefono.enabled = false;
                            /*}
                            if (!string.IsNullOrEmpty(_p.mail))
                                Pois.mail.text = _p.mail;
                            else
                            {*/
                            Pois.mail.text = string.Empty;
                            Pois.img_mail.color = lightgray;
                            Pois.mail.enabled = false;
                            //}

                            Color _c = new Color();
                            if (ColorUtility.TryParseHtmlString("#E8531E", out _c))
                                Pois.img_percorso_associato.color = _c;

                            Pois.percorso_associato.enabled = true;
                            //Pois.percorso_associato.text = _p.nome_percorso;
                            /*
                            if (_p.percorsi_associati)
                            {
                                List<PERCORSO> _PERCORSOList = _DBClass.GetPERCORSO(null, ID);
                                if (_PERCORSOList != null && _PERCORSOList.Count > 0)
                                {
                                    _percorso_associato = _PERCORSOList[0];
                                    Pois.percorso_associato.text = _percorso_associato.nome_percorso;
                                }
                            }
                            else
                            {
                                Pois.percorso_associato.text = string.Empty;
                                Pois.img_percorso_associato.color = lightgray;
                                Pois.percorso_associato.enabled = false;
                            }
                            
                            _latitudine_scelta = _p.longitudine;
                            _longitudine_scelta = _p.latitudine;
                            */
                            Pois.Btn_percorso_associato.gameObject.SetActive(true);
                            //Pois.show_percorso_associato.text = string.Empty;
                            if (string.IsNullOrEmpty(_p.percorso))
                            {
                                //Pois.percorso_associato.text = string.Empty;
                                Pois.img_percorso_associato.color = lightgray;
                                //Pois.percorso_associato.enabled = false;
                            }
                            DetailPOI.gameObject.SetActive(true);
                            var ap = Pois.scrollview.GetComponent<RectTransform>().offsetMin;
                            ap.y = 200;
                            Pois.scrollview.GetComponent<RectTransform>().offsetMin = ap;
                            Canvas.ForceUpdateCanvases();

                            ScrollRect sr = Pois.scrollview.GetComponent<ScrollRect>();
                            if (sr != null)
                                sr.verticalNormalizedPosition = 1f;

                            if (Pois.dettaglioItinerario != null)
                            {
                                Pois.dettaglioItinerario.SetActive(true);
                                Pois.dettaglioItinerario.transform.SetParent(Pois.descrizione.transform, false);
                                //Pois.dettaglioItinerario.transform.position = Vector3.zero;
                                //Debug.Log((Pois.dettaglioItinerario.transform.localPosition.y));
                                //Debug.Log((Pois.dettaglioItinerario.transform.localPosition.y - 2.0));
                                int tab = 150;
                                int altezza_pageslider = 0;
                                //#if UNITY_IOS
                                //			                    altezza_pageslider = -802;
                                //#endif

                                Pois.dettaglioItinerario.transform.localPosition = new Vector3(0, 0 + tab, 0);// .Translate(new Vector3(0, -1 * (Pois.dettaglioItinerario.transform.localPosition.y), 0));
                                if (_p.Listimages != null && _p.Listimages.Count != 0)
                                    //    Pois.dettaglioItinerario.transform.localPosition = new Vector3(0, 0, 0);// .Translate(new Vector3(0, -2, 0));
                                    //else
                                    Pois.dettaglioItinerario.transform.localPosition = new Vector3(0, altezza_pageslider + tab, 0);// Pois.dettaglioItinerario.transform.position = new Vector3(0, -802, 0);

                                int indice_dettaglio = 0;

                                List<DettaglioItinerario> dettagli_da_scrivere = new List<DettaglioItinerario>();
                                string t = "";
                                if (!string.IsNullOrEmpty(_p.tipo_percorso))
                                {
                                    //t = _p.tipo_percorso;
                                    t = Regex.Replace(_p.tipo_percorso, @"\b[a-z]", m => m.Value.ToUpper());
                                    // Risultato: "CamelCase"
                                }
                                if (!string.IsNullOrEmpty(_p.tipo_navigazione))
                                {
                                    if (!string.IsNullOrEmpty(t))
                                        t += ", ";
                                    t += _p.tipo_navigazione.ToUpper();
                                }
                                if (!string.IsNullOrEmpty(t))
                                    dettagli_da_scrivere.Add(new DettaglioItinerario() { label = _lingua_selezionata == 1 ? "Tipologia" : "Typology", value = t });

                                t = "";
                                if (!string.IsNullOrEmpty(_p.dislivello))
                                    t = _p.dislivello;
                                if (!string.IsNullOrEmpty(_p.lunghezza))
                                {
                                    if (!string.IsNullOrEmpty(t))
                                        t += ", ";
                                    //t += _lingua_selezionata == 1 ? "lunghezza " : "length ";
                                    t += _p.lunghezza;// + " km";
                                }
                                if (!string.IsNullOrEmpty(t))
                                    dettagli_da_scrivere.Add(new DettaglioItinerario() { label = _lingua_selezionata == 1 ? "Lunghezza" : "Length", value = t });

                                t = "";
                                if (!string.IsNullOrEmpty(_p.pendenza))
                                    t = _p.pendenza;
                                if (!string.IsNullOrEmpty(t))
                                    dettagli_da_scrivere.Add(new DettaglioItinerario() { label = _lingua_selezionata == 1 ? "Pendenza max" : "Max slope", value = t });

                                t = "";
                                if (!string.IsNullOrEmpty(_p.adatto_a))
                                    t = _p.adatto_a;
                                if (!string.IsNullOrEmpty(t))
                                    dettagli_da_scrivere.Add(new DettaglioItinerario() { label = _lingua_selezionata == 1 ? "Adatto a" : "Suitable for", value = t });

                                t = "";
                                if (!string.IsNullOrEmpty(_p.accessibilita))
                                    t = _p.accessibilita;
                                if (!string.IsNullOrEmpty(t))
                                    dettagli_da_scrivere.Add(new DettaglioItinerario() { label = _lingua_selezionata == 1 ? "Accessibilità" : "Accessibility", value = t });

                                t = "";
                                if (!string.IsNullOrEmpty(_p.tempo_percorrenza))
                                    t = _p.tempo_percorrenza;
                                if (!string.IsNullOrEmpty(t))
                                    dettagli_da_scrivere.Add(new DettaglioItinerario() { label = _lingua_selezionata == 1 ? "Tempo stimato" : "Travel time", value = t });

                                t = "";
                                //if (!string.IsNullOrEmpty(_p.tempo_percorrenza))
                                var poi = _DBClass.getPOI(_p.poi_id);
                                if (poi != null)
                                    t = $"{(Math.Sqrt((Math.Pow(poi[0].longitudine - _DBClass._longitudine, 2) + Math.Pow(poi[0].latitudine - _DBClass._latitudine, 2))) * 100).ToString("0.##")} km";

                                //"100 km";
                                if (!string.IsNullOrEmpty(t))
                                    dettagli_da_scrivere.Add(new DettaglioItinerario() { label = _lingua_selezionata == 1 ? "Distanza da te" : "Distance from you", value = t });
                                foreach (var aptext in Pois.ItemsItinerari)
                                    aptext.gameObject.SetActive(false);
                                foreach (var aptext in Pois.ItemsItinerari)
                                {

                                    if (indice_dettaglio < dettagli_da_scrivere.Count)
                                    {
                                        if (aptext.name == $"{(indice_dettaglio + 1)}")
                                        {
                                            aptext.gameObject.SetActive(true);
                                            foreach (var ap_inside in aptext.GetComponentsInChildren<Text>())
                                            {
                                                if (ap_inside.name == "label")
                                                {
                                                    ap_inside.text = dettagli_da_scrivere[indice_dettaglio].label;
                                                }
                                                else if (ap_inside.name == "value")
                                                {
                                                    ap_inside.text = dettagli_da_scrivere[indice_dettaglio].value;
                                                }
                                            }
                                            Pois.descrizione.text = "\n\n" + Pois.descrizione.text;
                                        }
                                    }
                                    indice_dettaglio++;
                                }
                                //Pois.descrizione.text = "\n\n\n\n\n\n\n\n\n\n"+ Pois.descrizione.text;
                            }
                            RiordinaElementiItinerario();
                        }
                    }
                    RiordinaElementiItinerario();
                }
            }
        }
    }


    private float CalcolaSporgenzaInferiorePageSlider(RectTransform slider)
    {
        if (slider == null)
            return 0f;

        float limiteInferiore = slider.rect.yMin;
        Vector3[] angoli = new Vector3[4];

        RectTransform[] elementi =
            slider.GetComponentsInChildren<RectTransform>(true);

        foreach (RectTransform elemento in elementi)
        {
            if (elemento == slider)
                continue;

            elemento.GetWorldCorners(angoli);

            foreach (Vector3 angolo in angoli)
            {
                float y = slider.InverseTransformPoint(angolo).y;
                limiteInferiore = Mathf.Min(limiteInferiore, y);
            }
        }

        return Mathf.Max(0f, slider.rect.yMin - limiteInferiore);
    }

    private void AggiornaSpazioPageSlider(
        RectTransform slider,
        RectTransform contenitore)
    {
        if (slider == null || contenitore == null)
            return;

        Canvas.ForceUpdateCanvases();

        // Rapporto altezza/larghezza dell'immagine.
        // 0.60 mantiene un formato orizzontale simile
        // a quello della schermata iniziale.
        float rapportoAltezza = 0.60f;

        float larghezza = slider.rect.width;

        if (larghezza <= 0)
        {
            Debug.LogError("PAGE SLIDER: larghezza non valida");
            return;
        }

        float altezzaCorretta = larghezza * rapportoAltezza;

        LayoutElement leSlider = slider.GetComponent<LayoutElement>();

        if (leSlider == null)
            leSlider = slider.gameObject.AddComponent<LayoutElement>();

        // Impedisce al PageSlider di espandersi verticalmente.
        leSlider.minHeight = altezzaCorretta;
        leSlider.preferredHeight = altezzaCorretta;
        leSlider.flexibleHeight = 0;
        leSlider.flexibleWidth = 1;

        RectTransform spacer = contenitore.Find(
            "SpazioPageSlider"
        ) as RectTransform;

        if (spacer == null)
        {
            GameObject spazio = new GameObject(
                "SpazioPageSlider",
                typeof(RectTransform),
                typeof(LayoutElement)
            );

            spacer = spazio.GetComponent<RectTransform>();
            spacer.SetParent(contenitore, false);
        }

        LayoutElement leSpacer = spacer.GetComponent<LayoutElement>();

        leSpacer.minHeight = 8f;
        leSpacer.preferredHeight = 8f;
        leSpacer.flexibleHeight = 0;

        Canvas.ForceUpdateCanvases();

        LayoutRebuilder.ForceRebuildLayoutImmediate(slider);

        Debug.Log(
            "PAGE SLIDER - Larghezza: " + larghezza +
            " | Altezza impostata: " + altezzaCorretta
        );
    }

    private void PreparaLayoutItinerarioUI()
    {
        if (Pois == null || Pois.descrizione == null || Pois.scrollview == null)
        {
            Debug.LogError("PREPARA LAYOUT: riferimenti Pois non validi");
            return;
        }

        ScrollRect sr = Pois.scrollview.GetComponentInParent<ScrollRect>(true);

        if (sr == null || sr.viewport == null || sr.content == null)
        {
            Debug.LogError("PREPARA LAYOUT: ScrollRect non valido");
            return;
        }

        scrollRectItinerario = sr;

        RectTransform rectNuovo = null;
        RectTransform originale = null;
        Transform pageSlider = null;

        float altezzaOriginalePageSlider = -1f;

        // Verifica se il contenitore è già stato creato
        if (sr.content.name == "ContentItinerarioUI")
        {
            rectNuovo = sr.content;

            originale = rectNuovo.Find("Content") as RectTransform;

            // Cerca PageSlider direttamente nel contenitore.
            pageSlider = rectNuovo.Find("PageSlider");

            // Se non lo trova, cerca dentro Content.
            if (pageSlider == null && originale != null)
            {
                pageSlider = originale.Find("PageSlider");

                // Se trovato dentro Content, lo sposta fuori.
                if (pageSlider != null)
                {
                    pageSlider.SetParent(rectNuovo, false);

                    Debug.Log(
                        "PAGE SLIDER: estratto da Content e spostato in ContentItinerarioUI"
                    );
                }
            }
        }
        else
        {
            // Prima apertura: recupera la gerarchia originale
            originale = sr.content;
            pageSlider = originale.Find("PageSlider");

            GameObject nuovoContent = new GameObject(
                "ContentItinerarioUI",
                typeof(RectTransform),
                typeof(VerticalLayoutGroup),
                typeof(ContentSizeFitter)
            );

            rectNuovo = nuovoContent.GetComponent<RectTransform>();

            rectNuovo.SetParent(sr.viewport, false);

            rectNuovo.anchorMin = new Vector2(0, 1);
            rectNuovo.anchorMax = new Vector2(1, 1);
            rectNuovo.pivot = new Vector2(0.5f, 1);
            rectNuovo.anchoredPosition = Vector2.zero;
            rectNuovo.sizeDelta = Vector2.zero;

            // Sposta il contenuto originale
            originale.SetParent(rectNuovo, false);

            // Sposta lo slider come elemento autonomo
            if (pageSlider != null)
                pageSlider.SetParent(rectNuovo, false);

            sr.content = rectNuovo;
        }
        if (pageSlider != null)
        {
            RectTransform rtSliderOriginale =
                pageSlider.GetComponent<RectTransform>();

            if (rtSliderOriginale != null)
            {
                altezzaOriginalePageSlider = rtSliderOriginale.rect.height;

                Debug.Log(
                    "PAGE SLIDER: altezza originale = " +
                    altezzaOriginalePageSlider
                );
            }
        }
        if (originale == null)
        {
            Debug.LogError("PREPARA LAYOUT: Content originale non trovato");
            return;
        }

        contentOriginale = originale;

        contenitoreItinerarioUI = rectNuovo.gameObject;

        VerticalLayoutGroup layout =
            rectNuovo.GetComponent<VerticalLayoutGroup>();

        if (layout == null)
            layout = rectNuovo.gameObject.AddComponent<VerticalLayoutGroup>();

        layout.padding = new RectOffset(8, 8, 4, 4);
        layout.spacing = 5;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        ContentSizeFitter fitter =
            rectNuovo.GetComponent<ContentSizeFitter>();

        if (fitter == null)
            fitter = rectNuovo.gameObject.AddComponent<ContentSizeFitter>();

        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Impostazioni del contenuto testuale
        RectTransform rtContent = originale.GetComponent<RectTransform>();

        rtContent.anchorMin = new Vector2(0, 1);
        rtContent.anchorMax = new Vector2(1, 1);
        rtContent.pivot = new Vector2(0.5f, 1);
        rtContent.anchoredPosition = Vector2.zero;
        rtContent.sizeDelta = Vector2.zero;

        LayoutElement leContent = originale.GetComponent<LayoutElement>();

        if (leContent == null)
            leContent = originale.gameObject.AddComponent<LayoutElement>();

        leContent.flexibleHeight = 0;
        leContent.flexibleWidth = 1;

        if (pageSlider != null)
        {
            pageSlider.SetParent(rectNuovo, false);

            RectTransform rtSlider =
                pageSlider.GetComponent<RectTransform>();

            LayoutElement leSlider =
                pageSlider.GetComponent<LayoutElement>();

            if (leSlider == null)
                leSlider = pageSlider.gameObject.AddComponent<LayoutElement>();

            // Non utilizzare più l'altezza complessiva dei pannelli.
            // Mantieni quella originale dello slider.
            leSlider.minHeight = altezzaOriginalePageSlider;
            leSlider.preferredHeight = altezzaOriginalePageSlider;
            leSlider.flexibleHeight = 0;
            leSlider.flexibleWidth = 1;

            rtSlider.SetAsFirstSibling();

            // Aggiorna lo spazio occupato dai pannelli sottostanti
            Canvas.ForceUpdateCanvases();

            LayoutRebuilder.ForceRebuildLayoutImmediate(rtSlider);

            AggiornaSpazioPageSlider(rtSlider, rectNuovo);

            // Ordine stabile ad ogni apertura
            rtSlider.SetAsFirstSibling();
        }

        // Mantiene l'ordine degli altri elementi già esistenti
        Transform introduzione = rectNuovo.Find("IntroduzioneItinerario");
        Transform card = rectNuovo.Find("CardTappeItinerario");
        Transform spacer = rectNuovo.Find("SpazioPageSlider");

        int indice = 0;

        if (pageSlider != null)
            pageSlider.SetSiblingIndex(indice++);

        if (spacer != null)
            spacer.SetSiblingIndex(indice++);

        if (introduzione != null)
            introduzione.SetSiblingIndex(indice++);

        if (card != null)
            card.SetSiblingIndex(indice++);

        originale.SetSiblingIndex(indice);

        sr.content = rectNuovo;

        Canvas.ForceUpdateCanvases();

        LayoutRebuilder.ForceRebuildLayoutImmediate(rectNuovo);

        Debug.Log("Layout itinerario preparato e ordine ripristinato.");
        StampaGerarchiaItinerario(rectNuovo);
    }


    private string GetPercorsoGerarchia(Transform t)
    {
        string percorso = "";

        while (t != null)
        {
            percorso = t.name + (string.IsNullOrEmpty(percorso)
                ? ""
                : "/" + percorso);

            t = t.parent;
        }

        return percorso;
    }
    private Color coloreTappa = new Color32(232, 83, 30, 255);
    private Color coloreSeparatore = new Color32(232, 224, 213, 255);



    private void CreaIntroduzioneItinerarioUI(string testo)
    {
        if (contenitoreItinerarioUI == null)
            return;

        Transform parent = contenitoreItinerarioUI.transform;

        // Elimina un'eventuale introduzione precedente
        Transform precedente = parent.Find("IntroduzioneItinerario");

        if (precedente != null)
        {
            precedente.name = "IntroduzioneItinerario_DaEliminare";
            Destroy(precedente.gameObject);
        }

        // Se non c'è testo, non creare il componente
        //if (string.IsNullOrWhiteSpace(testo))
        //    return;

        // Individua il punto dopo cui inserire l'introduzione
        Transform spacer = parent.Find("SpazioPageSlider");
        Transform pageSlider = parent.Find("PageSlider");

        int indiceInserimento = 0;

        if (spacer != null)
        {
            indiceInserimento = spacer.GetSiblingIndex() + 1;
        }
        else if (pageSlider != null)
        {
            indiceInserimento = pageSlider.GetSiblingIndex() + 1;
        }

        // Crea l'oggetto introduzione
        GameObject oggetto = new GameObject(
            "IntroduzioneItinerario",
            typeof(RectTransform),
            typeof(TextMeshProUGUI),
            typeof(LayoutElement)
        );

        oggetto.transform.SetParent(parent, false);

        oggetto.transform.SetSiblingIndex(
            Mathf.Min(indiceInserimento, parent.childCount - 1)
        );

        TextMeshProUGUI tmp = oggetto.GetComponent<TextMeshProUGUI>();

        // Mantiene lo stile del testo originale
        tmp.font = Pois.descrizione.font;
        tmp.fontSharedMaterial = Pois.descrizione.fontSharedMaterial;
        tmp.fontSize = Pois.descrizione.fontSize;
        tmp.fontStyle = Pois.descrizione.fontStyle;
        tmp.color = Pois.descrizione.color;
        tmp.alignment = Pois.descrizione.alignment;
        tmp.enableWordWrapping = Pois.descrizione.enableWordWrapping;
        tmp.richText = true;
        tmp.margin = Pois.descrizione.margin;
        tmp.lineSpacing = Pois.descrizione.lineSpacing;
        tmp.paragraphSpacing = Pois.descrizione.paragraphSpacing;
        tmp.raycastTarget = false;

        tmp.text = _DBClass.pulisciHTML(testo);

        LayoutElement le = oggetto.GetComponent<LayoutElement>();
        le.flexibleWidth = 1;
        le.flexibleHeight = 0;
    }

    private void CreaCardTappeUI(List<(int ordine, string nome)> tappe)
    {
        if (contenitoreItinerarioUI == null)
            return;

        Transform content = contenitoreItinerarioUI.transform;
        Transform cardPrecedente = content.Find("CardTappeItinerario");

        if (cardPrecedente != null)
        {
            cardPrecedente.name = "CardTappeItinerario_DaEliminare";
            Destroy(cardPrecedente.gameObject);
        }

        if (tappe == null || tappe.Count == 0)
            return;

        GameObject card = new GameObject(
            "CardTappeItinerario",
            typeof(RectTransform),
            typeof(Image),
            typeof(VerticalLayoutGroup),
            typeof(ContentSizeFitter),
            typeof(LayoutElement)
        );

        card.transform.SetParent(content, false);
        RectTransform rectCard = card.GetComponent<RectTransform>();

        rectCard.anchorMin = new Vector2(0f, rectCard.anchorMin.y);
        rectCard.anchorMax = new Vector2(1f, rectCard.anchorMax.y);
        rectCard.offsetMin = new Vector2(0f, rectCard.offsetMin.y);
        rectCard.offsetMax = new Vector2(0f, rectCard.offsetMax.y);

        // La card viene collocata dopo l'introduzione
        // e prima del testo dettagliato delle tappe.
        Transform introduzione = content.Find("IntroduzioneItinerario");

        card.transform.SetSiblingIndex(
            introduzione != null ? introduzione.GetSiblingIndex() + 1 : 0
        );

        Image sfondo = card.GetComponent<Image>();
        sfondo.color = new Color(1f, 1f, 1f, 0f);



        VerticalLayoutGroup layout = card.GetComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(0, 0, 60, 0);
        layout.spacing = 0;
        layout.childAlignment = TextAnchor.UpperLeft;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        ContentSizeFitter fitter = card.GetComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;

        LayoutElement leCard = card.GetComponent<LayoutElement>();
        leCard.flexibleWidth = 1;
        leCard.flexibleHeight = 0;

        // Titolo
        GameObject titolo = new GameObject(
            "TitoloTappe",
            typeof(RectTransform),
            typeof(TextMeshProUGUI),
            typeof(LayoutElement)
        );

        titolo.transform.SetParent(card.transform, false);

        TextMeshProUGUI tmpTitolo = titolo.GetComponent<TextMeshProUGUI>();
        tmpTitolo.text = _lingua_selezionata == 1
            ? "TAPPE DELL'ITINERARIO"
            : "ITINERARY STAGES";

        tmpTitolo.fontSize = 20;
        tmpTitolo.fontStyle = FontStyles.Bold;
        tmpTitolo.color = new Color32(181, 169, 154, 255);
        tmpTitolo.raycastTarget = false;
        titolo.GetComponent<LayoutElement>().preferredHeight = 50;

        for (int i = 0; i < tappe.Count; i++)
        {
            int ordine = tappe[i].ordine;
            string nomeTappa = tappe[i].nome;

            GameObject riga = CreaRigaTappaUI(
                card.transform,
                i + 1,
                nomeTappa,
                i == 0,
                i == tappe.Count - 1
            );

            Button btn = riga.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;

            btn.onClick.AddListener(() =>
            {
                Debug.Log("CLICCATA TAPPA: " + ordine + " - " + nomeTappa);
                VaiAllaTappa(ordine);
            });
            if (i < tappe.Count - 1)
            {
                GameObject separatore = new GameObject(
                    "Separatore",
                    typeof(RectTransform),
                    typeof(Image),
                    typeof(LayoutElement)
                );

                separatore.transform.SetParent(card.transform, false);

                Image imgSep = separatore.GetComponent<Image>();
                imgSep.color = coloreSeparatore;

                LayoutElement leSep = separatore.GetComponent<LayoutElement>();
                leSep.minHeight = 1;
                leSep.preferredHeight = 1;
                leSep.flexibleHeight = 0;
            }

        }
    }

    private void RiordinaElementiItinerario()
    {
        if (contenitoreItinerarioUI == null)
            return;

        Transform parent = contenitoreItinerarioUI.transform;

        Transform pageSlider = parent.Find("PageSlider");

        if (pageSlider == null)
        {
            Transform contentOriginale = parent.Find("Content");

            if (contentOriginale != null)
            {
                pageSlider = contentOriginale.Find("PageSlider");

                if (pageSlider != null)
                {
                    pageSlider.SetParent(parent, false);

                    Debug.Log(
                        "PAGE SLIDER: recuperato da Content durante il riordino"
                    );
                }
            }
        }

        Transform spacer = parent.Find("SpazioPageSlider");
        Transform introduzione = parent.Find("IntroduzioneItinerario");
        Transform card = parent.Find("CardTappeItinerario");
        Transform content = parent.Find("Content");

        int indice = 0;

        if (pageSlider != null)
            pageSlider.SetSiblingIndex(indice++);

        if (spacer != null)
            spacer.SetSiblingIndex(indice++);

        if (introduzione != null)
            introduzione.SetSiblingIndex(indice++);

        if (card != null)
            card.SetSiblingIndex(indice++);

        if (content != null)
            content.SetSiblingIndex(indice++);

        Canvas.ForceUpdateCanvases();

        LayoutRebuilder.ForceRebuildLayoutImmediate(
            parent.GetComponent<RectTransform>()
        );

        Debug.Log("ORDINE ITINERARIO RIPRISTINATO");
        StampaGerarchiaItinerario(parent);
    }
    private static Sprite spriteCerchioTappa;
    private static Sprite spriteRigaAngoliSuperiori;
    private static Sprite spriteRigaAngoliInferiori;



    private Sprite CreaSpriteForma(
        bool cerchio,
        bool arrotondaAlto,
        bool arrotondaBasso)
    {
        const int dimensione = 64;
        const int raggio = 40;
        const int antiAliasing = 4;

        Texture2D texture = new Texture2D(
            dimensione,
            dimensione,
            TextureFormat.RGBA32,
            false
        );

        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;

        float raggioQuadrato = raggio * raggio;

        for (int y = 0; y < dimensione; y++)
        {
            for (int x = 0; x < dimensione; x++)
            {
                int coperti = 0;

                for (int sy = 0; sy < antiAliasing; sy++)
                {
                    for (int sx = 0; sx < antiAliasing; sx++)
                    {
                        float px = x + (sx + 0.5f) / antiAliasing;
                        float py = y + (sy + 0.5f) / antiAliasing;

                        bool dentro = true;

                        if (cerchio)
                        {
                            float raggioCerchio = dimensione / 2f;

                            float dx = px - dimensione / 2f;
                            float dy = py - dimensione / 2f;

                            dentro =
                                dx * dx + dy * dy <= raggioCerchio * raggioCerchio;
                        }
                        else
                        {
                            // Angoli superiori
                            if (arrotondaAlto && py > dimensione - raggio)
                            {
                                if (px < raggio)
                                {
                                    float dx = px - raggio;
                                    float dy = py - (dimensione - raggio);

                                    dentro = dx * dx + dy * dy <= raggioQuadrato;
                                }
                                else if (px > dimensione - raggio)
                                {
                                    float dx = px - (dimensione - raggio);
                                    float dy = py - (dimensione - raggio);

                                    dentro = dx * dx + dy * dy <= raggioQuadrato;
                                }
                            }

                            // Angoli inferiori
                            if (arrotondaBasso && py < raggio)
                            {
                                if (px < raggio)
                                {
                                    float dx = px - raggio;
                                    float dy = py - raggio;

                                    dentro = dx * dx + dy * dy <= raggioQuadrato;
                                }
                                else if (px > dimensione - raggio)
                                {
                                    float dx = px - (dimensione - raggio);
                                    float dy = py - raggio;

                                    dentro = dx * dx + dy * dy <= raggioQuadrato;
                                }
                            }
                        }

                        if (dentro)
                            coperti++;
                    }
                }

                float alpha = (float)coperti /
                    (antiAliasing * antiAliasing);

                texture.SetPixel(
                    x,
                    y,
                    new Color(1f, 1f, 1f, alpha)
                );
            }
        }

        texture.Apply();

        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0, 0, dimensione, dimensione),
            new Vector2(0.5f, 0.5f),
            100,
            0,
            SpriteMeshType.FullRect,
            new Vector4(raggio, raggio, raggio, raggio)
        );

        return sprite;
    }



    private Sprite GetSpriteCerchioTappa()
    {
        if (spriteCerchioTappa == null)
            spriteCerchioTappa = CreaSpriteForma(true, false, false);

        return spriteCerchioTappa;
    }

    private Sprite GetSpriteRigaPrimaTappa()
    {
        if (spriteRigaAngoliSuperiori == null)
            spriteRigaAngoliSuperiori = CreaSpriteForma(false, true, false);

        return spriteRigaAngoliSuperiori;
    }

    private Sprite GetSpriteRigaUltimaTappa()
    {
        if (spriteRigaAngoliInferiori == null)
            spriteRigaAngoliInferiori = CreaSpriteForma(false, false, true);

        return spriteRigaAngoliInferiori;
    }

    private void VaiAllaTappa(int ordine)
    {
        if (Pois == null || Pois.descrizione == null)
            return;

        TMP_Text testo = Pois.descrizione;

        testo.ForceMeshUpdate();

        string linkDaCercare = "ancora_tappa_" + ordine;

        int indiceLink = -1;

        for (int i = 0; i < testo.textInfo.linkInfo.Length; i++)
        {
            if (testo.textInfo.linkInfo[i].GetLinkID() == linkDaCercare)
            {
                indiceLink = i;
                break;
            }
        }

        if (indiceLink < 0)
        {
            Debug.LogWarning("Ancora non trovata: " + linkDaCercare);
            return;
        }

        TMP_LinkInfo link = testo.textInfo.linkInfo[indiceLink];

        int indiceCarattere = link.linkTextfirstCharacterIndex;

        int numeroRiga = testo.textInfo.characterInfo[indiceCarattere].lineNumber;

        float posizioneY = testo.textInfo.lineInfo[numeroRiga].ascender;

        ScrollRect sr = testo.GetComponentInParent<ScrollRect>(true);

        if (sr == null || sr.content == null || sr.viewport == null)
        {
            Debug.LogError("ScrollRect non trovato per la descrizione itinerario.");
            return;
        }

        Vector3 posizioneMondo = testo.rectTransform.TransformPoint(
            new Vector3(0, posizioneY, 0)
        );

        Vector3 posizioneContent = sr.content.InverseTransformPoint(posizioneMondo);

        float distanzaDallAlto = sr.content.rect.yMax - posizioneContent.y;

        float altezzaScorrimento = sr.content.rect.height - sr.viewport.rect.height;

        if (altezzaScorrimento <= 0)
            return;

        float posizioneNormalizzata = 1f - (distanzaDallAlto / altezzaScorrimento);

        sr.verticalNormalizedPosition = Mathf.Clamp01(posizioneNormalizzata);
    }


    private GameObject CreaRigaTappaUI(
        Transform parent,
        int numero,
        string nome,
        bool primaRiga,
        bool ultimaRiga
    )
    {
        GameObject riga = new GameObject(
            "RigaTappa_" + numero,
            typeof(RectTransform),
            typeof(Image),
            typeof(HorizontalLayoutGroup),
            typeof(LayoutElement)
        );

        riga.transform.SetParent(parent, false);

        Image sfondo = riga.GetComponent<Image>();
        sfondo.color = Color.white;

        // Arrotondamento degli angoli della riga
        if (primaRiga && ultimaRiga)
        {
            sfondo.sprite = CreaSpriteForma(false, true, true);
        }
        else if (primaRiga)
        {
            sfondo.sprite = GetSpriteRigaPrimaTappa();
        }
        else if (ultimaRiga)
        {
            sfondo.sprite = GetSpriteRigaUltimaTappa();
        }

        if (sfondo.sprite != null)
            sfondo.type = Image.Type.Sliced;

        LayoutElement leRiga = riga.GetComponent<LayoutElement>();
        leRiga.minHeight = 96;
        leRiga.preferredHeight = 96;
        leRiga.flexibleHeight = 0;
        leRiga.flexibleWidth = 1;

        HorizontalLayoutGroup layout = riga.GetComponent<HorizontalLayoutGroup>();
        layout.padding = new RectOffset(12, 12, 4, 4);
        layout.spacing = 16;
        layout.childAlignment = TextAnchor.MiddleLeft;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        // Cerchio numerato
        GameObject cerchio = new GameObject(
            "Numero",
            typeof(RectTransform),
            typeof(Image),
            typeof(LayoutElement)
        );

        cerchio.transform.SetParent(riga.transform, false);

        Image imgCerchio = cerchio.GetComponent<Image>();
        imgCerchio.sprite = GetSpriteCerchioTappa();
        imgCerchio.type = Image.Type.Simple;
        imgCerchio.preserveAspect = true;
        imgCerchio.color = coloreTappa;

        LayoutElement leCerchio = cerchio.GetComponent<LayoutElement>();
        leCerchio.minWidth = 76;
        leCerchio.preferredWidth = 76;
        leCerchio.minHeight = 76;
        leCerchio.preferredHeight = 76;

        // Numero nel cerchio
        GameObject testoNumero = new GameObject(
            "TestoNumero",
            typeof(RectTransform),
            typeof(TextMeshProUGUI)
        );

        testoNumero.transform.SetParent(cerchio.transform, false);

        TextMeshProUGUI tmpNumero = testoNumero.GetComponent<TextMeshProUGUI>();
        tmpNumero.fontMaterial = new Material(tmpNumero.fontSharedMaterial);
        tmpNumero.fontMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, 0f);
        tmpNumero.text = numero.ToString();
        tmpNumero.fontSize = 36;
        tmpNumero.fontStyle = FontStyles.Bold;
        tmpNumero.color = Color.white;
        tmpNumero.alignment = TextAlignmentOptions.Center;
        tmpNumero.raycastTarget = false;

        RectTransform rectNumero = testoNumero.GetComponent<RectTransform>();
        rectNumero.anchorMin = Vector2.zero;
        rectNumero.anchorMax = Vector2.one;
        rectNumero.offsetMin = Vector2.zero;
        rectNumero.offsetMax = Vector2.zero;

        // Nome tappa
        GameObject testoNome = new GameObject(
            "NomeTappa",
            typeof(RectTransform),
            typeof(TextMeshProUGUI),
            typeof(LayoutElement)
        );

        testoNome.transform.SetParent(riga.transform, false);

        TextMeshProUGUI tmpNome = testoNome.GetComponent<TextMeshProUGUI>();
        tmpNome.fontMaterial = new Material(tmpNome.fontSharedMaterial);
        tmpNome.fontMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, 0f);
        tmpNome.richText = false;
        tmpNome.text = nome;
        tmpNome.fontSize = 40;
        tmpNome.fontStyle = FontStyles.Bold;
        tmpNome.color = coloreTappa;
        tmpNome.enableWordWrapping = true;
        tmpNome.alignment = TextAlignmentOptions.Left;
        tmpNome.raycastTarget = false;

        LayoutElement leNome = testoNome.GetComponent<LayoutElement>();
        leNome.flexibleWidth = 1;

        return riga;
    }

    private void StampaGerarchiaItinerario(Transform elemento, int livello = 0)
    {
        if (elemento == null)
            return;

        string prefisso = new string(' ', livello * 2);

        Debug.Log(
            prefisso + elemento.name +
            " | TMP: " + (elemento.GetComponent<TMP_Text>() != null) +
            " | ScrollRect: " + (elemento.GetComponent<ScrollRect>() != null) +
            " | Layout: " + (elemento.GetComponent<VerticalLayoutGroup>() != null)
        );

        foreach (Transform figlio in elemento)
            StampaGerarchiaItinerario(figlio, livello + 1);
    }
    private static void IconaPerTipo(string _p, UnityEngine.UI.Image _img_)
    {
        string hexColor = "#E0501F";
        if (_p == "accoglienza-e-ricettivita")
        {
            _img_.sprite = Resources.Load<Sprite>("Icone/ACCOGLIENZA-bianco");
            hexColor = "#E0501F";
        }
        if (_p == "enogastronomico")
        {
            _img_.sprite = Resources.Load<Sprite>("Icone/enogastronomico");
            hexColor = "#E0501F";
        }
        if (_p == "manifatturiero")
        {
            _img_.sprite = Resources.Load<Sprite>("Icone/manifatturiero");
            hexColor = "#0E9E74";
        }
        if (_p == "naturalistico")
        {
            _img_.sprite = Resources.Load<Sprite>("Icone/naturalistico");
            hexColor = "#0E9E74";
        }
        if (_p == "religioso")
        {
            _img_.sprite = Resources.Load<Sprite>("Icone/religioso");
            hexColor = "#3E4EA0";
        }
        if (_p == "storico-artistico")
        {
            _img_.sprite = Resources.Load<Sprite>("Icone/storico_artistico");
            hexColor = "#C81820";
        }
        if (_p == "tempo-libero-e-sport")
        {
            _img_.sprite = Resources.Load<Sprite>("Icone/tempo_libero_e_sport_bianco");
            hexColor = "#3E4EA0";
        }
        if (_p == "varie")
        {
            _img_.sprite = Resources.Load<Sprite>("Icone/varie-bianco");
            hexColor = "#0E9E74";
        }
        if (_p == "ar-vr")
        {
            _img_.sprite = Resources.Load<Sprite>("Icone/ar");
            hexColor = "#000000";
        }
        if (_p == "iot")
        {

            _img_.sprite = Resources.Load<Sprite>("Icone/iot");
            hexColor = "#000000";
        }
        // Crei una variabile colore vuota
        Color myColor;

        // Se la conversione va a buon fine, 'myColor' conterrà il tuo colore rosso/arancione
        if (ColorUtility.TryParseHtmlString(hexColor, out myColor))
        {
            _img_.color = myColor;
        }
    }

    public void BuildSpriteAssetFromDB(List<Texture2D> dbTextures, TMP_Text myText)
    {
        if (dbTextures == null || myText == null) return;

        // 1. Crea l'Atlas
        Texture2D atlas = new Texture2D(2048, 2048);
        Rect[] rects = atlas.PackTextures(dbTextures.ToArray(), 2, 2048);

        // 2. Istanza Sprite Asset
        TMP_SpriteAsset spriteAsset = ScriptableObject.CreateInstance<TMP_SpriteAsset>();

        // --- INIZIALIZZAZIONE FORZATA DELLE LISTE (Anti-NullReference) ---
        var fields = typeof(TMP_SpriteAsset).GetFields(BindingFlags.NonPublic | BindingFlags.Instance);
        foreach (var f in fields)
        {
            if (f.FieldType == typeof(List<TMP_SpriteCharacter>)) f.SetValue(spriteAsset, new List<TMP_SpriteCharacter>());
            if (f.FieldType == typeof(List<TMP_SpriteGlyph>)) f.SetValue(spriteAsset, new List<TMP_SpriteGlyph>());
            if (f.FieldType == typeof(List<TMP_Sprite>)) f.SetValue(spriteAsset, new List<TMP_Sprite>());
        }
        // -----------------------------------------------------------------

        spriteAsset.spriteSheet = atlas;
        spriteAsset.material = new Material(Shader.Find("TextMeshPro/Sprite"));
        spriteAsset.material.mainTexture = atlas;

        // --- INIZIALIZZAZIONE FORZATA (Soluzione Finale) ---
        BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public;

        // Inizializziamo i campi per Nome (copre quasi tutte le versioni di TMP)
        string[] fieldNames = { "m_SpriteCharacterTable", "m_SpriteGlyphTable", "spriteCharacterTable", "spriteGlyphTable", "spriteInfoList" };

        foreach (string name in fieldNames)
        {
            FieldInfo field = typeof(TMP_SpriteAsset).GetField(name, flags);
            if (field != null)
            {
                // Se il campo è una lista di Character
                if (field.FieldType == typeof(List<TMP_SpriteCharacter>))
                    field.SetValue(spriteAsset, new List<TMP_SpriteCharacter>());
                // Se il campo è una lista di Glyph
                else if (field.FieldType == typeof(List<TMP_SpriteGlyph>))
                    field.SetValue(spriteAsset, new List<TMP_SpriteGlyph>());
                // Se è la vecchia lista Sprite
                else if (field.FieldType == typeof(List<TMP_Sprite>))
                    field.SetValue(spriteAsset, new List<TMP_Sprite>());
            }
        }

        // Verifica di emergenza: se la Reflection fallisce, usiamo le proprietà pubbliche
        if (spriteAsset.spriteCharacterTable == null)
        {
            // Nota: Se questo dà errore CS0272, la Reflection SOPRA doveva funzionare.
            // Se non ha funzionato, controlla la versione di TMP nel Package Manager.
        }
        //

        // 4. UNICO CICLO: Popoliamo Glifi e Caratteri insieme
        for (int i = 0; i < dbTextures.Count; i++)
        {
            // Crea il Glifo (Dati Geometrici)
            TMP_SpriteGlyph glyph = new TMP_SpriteGlyph();
            glyph.index = (uint)i;
            glyph.glyphRect = new GlyphRect(
                (int)(rects[i].x * atlas.width),
                (int)(rects[i].y * atlas.height),
                (int)(rects[i].width * atlas.width),
                (int)(rects[i].height * atlas.height)
            );
            glyph.metrics = new GlyphMetrics(glyph.glyphRect.width, glyph.glyphRect.height, 0, glyph.glyphRect.height * 0.8f, glyph.glyphRect.width);
            glyph.scale = 1.0f;
            spriteAsset.spriteGlyphTable.Add(glyph);

            // Crea il Carattere (Dati Logici/Nome)
            // Passando glyph al costruttore, colleghiamo correttamente il Glyph ID
            TMP_SpriteCharacter character = new TMP_SpriteCharacter((uint)i, glyph);
            character.name = dbTextures[i].name;
            character.scale = 1.0f;

            spriteAsset.spriteCharacterTable.Add(character);
        }

        // 5. Genera tabelle di ricerca
        spriteAsset.UpdateLookupTables();

        // 6. Assegna
        myText.spriteAsset = spriteAsset;
        myText.ForceMeshUpdate();
    }
    public void CloseDetailPOI()
    {
        if (PlayerPrefs.GetInt("show_grid_poi") == 2)
            PlayerPrefs.SetInt("show_grid_poi", 1);
        // Create a temporary reference to the current scene.
        // Retrieve the name of this scene.
        if (SceneManager.GetActiveScene().name == "Map")
        {
            if (GameObject.FindObjectOfType<ICanvas>() != null)
            {
                GameObject.FindObjectOfType<ICanvas>().search_filterPOI = _from_search_filter;
                GameObject.FindObjectOfType<ICanvas>().panel_all_White.SetActive(_from_search_filter);
            }
        }
        //if(PanelDownOfPanlMap != null)
        //    PanelDownOfPanlMap.SetActive(true);
        DetailPOI.enabled = false;
        DetailPOI.gameObject.SetActive(false);

        if (portami_la != null)
            portami_la.gameObject.SetActive(false);

        // Riattiva la mappa senza ricrearla
        if (PanelMAP != null)
            PanelMAP.SetActive(true);
    }
    public void Mostra_nella_mappa()
    {
        Debug.Log("Mostra_nella_mappa");
        //if (SceneManager.GetActiveScene().name == "Menu")
        //{
        PlayerPrefs.SetString("id_select", ID_selected.text);
        PlayerPrefs.SetString("show_on_freemap", "1");
        PlayerPrefs.SetString("SpostaCentro_freemap", _longitudine_scelta.ToString() + "_" + _latitudine_scelta.ToString());
        //}
        CloseDetailPOI();
        PlayerPrefs.SetInt("show_grid_poi", 0);

        if (GameObject.FindObjectOfType<ICanvas>() != null)
            GameObject.FindObjectOfType<ICanvas>().search_filterPOI = false;
        //if (PanelDownOfPanlMap != null)
        //    PanelDownOfPanlMap.SetActive(true);

        DetailPOI.enabled = false;
        if (GameObject.FindObjectOfType<Panel_POI>().isActiveAndEnabled)
            GameObject.FindObjectOfType<Panel_POI>().id_selected.text = ID_selected.text;
        if (GameObject.FindObjectOfType<FreeMap>() != null)
            GameObject.FindObjectOfType<FreeMap>().SpostaCentro(_longitudine_scelta, _latitudine_scelta);
    }
    public void set_ID_selected_NULL()
    {
        if (!string.IsNullOrEmpty(ID_selected.text))
        {
            ID_selected.text = string.Empty;
            GameObject.FindObjectOfType<FreeMap>().Ricalcola_Centro(false);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // First, get the index of the link clicked. Each of the links in the text has its own index.
        var linkIndex = TMP_TextUtilities.FindIntersectingLink(Pois.descrizione, Input.mousePosition, null);
        if (linkIndex >= 0)
        {
            // As the order of the links can vary easily (e.g. because of multi-language support),
            // you need to get the ID assigned to the links instead of using the index as a base for our decisions.
            // you need the LinkInfo array from the textInfo member of the TextMesh Pro object for that.
            var linkId = Pois.descrizione.textInfo.linkInfo[linkIndex].GetLinkID();

            // Now finally you have the ID in hand to decide what to do. Don't forget,
            // you don't need to make it act like an actual link, instead of opening a web page,
            // any kind of functions can be called.

            Debug.Log($"URL clicked: linkInfo[{linkIndex}].id={linkId}");

            // Let's see that web page!
            //Application.OpenURL(url);
            PlayerPrefs.SetString("poi_selezionato_collegato_ad_un_percorso", linkId);
        }
    }
}
