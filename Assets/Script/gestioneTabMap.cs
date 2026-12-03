
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class gestioneTabMap : MonoBehaviour
{
    private int _button_selected = 0;
    public List<Button> buttons;
    public List<GameObject> OggettiXbuttons;

    public GameObject OggettoDaSpostare;
    private Vector3 _original_position;

    public GameObject OggettoDaRimpicciolire;
    private Vector3 _original_scale;

    void Start()
    {
        _original_position = OggettoDaSpostare.transform.position;
        _original_scale = OggettoDaRimpicciolire.transform.position;
    }

    public void setButtonSelected(int button_selected)
    {
        // Ripristina posizione e dimensioni originali
        OggettoDaSpostare.transform.position = _original_position;
        OggettoDaRimpicciolire.transform.position = _original_scale;

        _button_selected = button_selected;

        for (int i = 0; i < buttons.Count; i++)
        {
            if (i == _button_selected)
            {
                List<Image> images = buttons[i]
                    .GetComponentsInChildren<Image>(true).ToList();

                foreach (Image img in images)
                {
                    if (img.name == "Image_selected")
                    {
                        if (!img.gameObject.activeSelf)
                        {
                            // Abbassa l'oggetto
                            OggettoDaSpostare.transform.position =
                                _original_position + new Vector3(0, -300f, 0);
                            OggettoDaRimpicciolire.transform.position = _original_scale + new Vector3(0, -300f, 0);
                        }

                        img.gameObject.SetActive(!img.gameObject.activeSelf);
                        OggettiXbuttons[i].SetActive(!OggettiXbuttons[i].activeSelf);
                    }
                }
            }
            else
            {
                List<Image> images = buttons[i]
                    .GetComponentsInChildren<Image>(true).ToList();

                foreach (Image img in images)
                {
                    if (img.name == "Image_selected")
                    {
                        if (img.gameObject.activeSelf)
                        {
                            img.gameObject.SetActive(false);
                            OggettiXbuttons[i].SetActive(false);
                        }
                    }
                }
            }
        }
    }
}
