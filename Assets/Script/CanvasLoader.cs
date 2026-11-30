using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class CanvasLoader : MonoBehaviour
{
    public Text lblCaricamento;
    public Image logo;
    public RawImage _RawImage;

    private int _lingua_selezionata = 1;
    // Start is called before the first frame update
    void Start()
    {
        _lingua_selezionata = PlayerPrefs.GetInt("lingua_selezionata");
        if (lblCaricamento != null)
            lblCaricamento.text = _lingua_selezionata == 1 ? "Caricamento ..." : "Loading ...";
    }
    private void Update()
    {
        if (logo != null)
            logo.transform.Rotate(0, 0, -0.4f);
    }
    void OnEnable()
    {
        if (_RawImage != null)
        {
            VideoPlayer videoPlayer = GetComponent<VideoPlayer>();
            videoPlayer.Play();
        }
    }

}
