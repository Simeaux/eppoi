using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using GoodEnough.TextToSpeech;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static DBClass;

using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Linq;
using UnityEngine.Analytics;

using UnityEngine.Android;

public class ReadForMe : MonoBehaviour
{
    public TMP_Text testo;
    public Button Btn_play;
    public Button Btn_stop;
    public Button Container;
    public GameObject ReaderPanel;
    public Text txtLabel;

    private Color lightgray = new Color(0.8f, 0.8f, 0.8f, 1.0f);

#if UNITY_ANDROID
    AndroidJavaObject _tts;
    TTSListener listener;
    private bool _ttsReady = false;
#endif

    public void Start()
    {
#if UNITY_ANDROID
        try
        {
            AndroidJavaObject currentActivity = AndroidApplication.currentActivity;

            if (currentActivity == null)
            {
                UnityEngine.Debug.LogError("ReadForMe: Activity Android non disponibile.");
                return;
            }

            AndroidJavaObject context =
                currentActivity.Call<AndroidJavaObject>("getApplicationContext");

            listener = new TTSListener(this);

            _tts = new AndroidJavaObject(
                "android.speech.tts.TextToSpeech",
                context,
                listener
            );

            context.Dispose();

            UnityEngine.Debug.Log("ReadForMe: inizializzazione TTS avviata.");
        }
        catch (System.Exception e)
        {
            UnityEngine.Debug.LogError("ReadForMe: errore inizializzazione TTS: " + e);
        }
#endif
    }

    private void OnEnable()
    {
        Container.enabled = true;
        if ((testo != null))
        {
            if (string.IsNullOrEmpty(testo.text) || string.IsNullOrWhiteSpace(testo.text))
            {
                Container.enabled = false;
                Container.gameObject.GetComponentInParent<Image>().color = lightgray;
                txtLabel.color = lightgray;
            }
            else
            {
                var hexColor = "#B0A695";
                Color myColor;

                // Se la conversione va a buon fine, 'myColor' conterrà il tuo colore rosso/arancione
                if (ColorUtility.TryParseHtmlString(hexColor, out myColor))
                {
                    Container.gameObject.GetComponentInParent<Image>().color = myColor;
                    txtLabel.color = myColor;
                }
            }
        }
    }
    // Start is called before the first frame update
    void Update()
    {
        if (!(testo != null) && Container.enabled)
        {
            Container.enabled = false;
            Container.gameObject.GetComponentInParent<Image>().color = lightgray;
            txtLabel.color = lightgray;
        }
        else if (testo != null && testo.isActiveAndEnabled && !Container.enabled)
        {
            Container.enabled = true;
            Container.gameObject.GetComponentInParent<Image>().color = Color.black;
            txtLabel.color = Color.black;
        }
        if (TTS.IsSpeaking && Btn_play.gameObject.activeSelf)
            setPlayButton(false);
        if (!TTS.IsSpeaking && !Btn_play.gameObject.activeSelf)
            setPlayButton(true);
    }
    private Process ttsProcess;

#if UNITY_IOS
    [DllImport("__Internal")]
    private static extern void _iosSpeak(string text, string language);
    [DllImport("__Internal")]
    private static extern void _iosStopSpeak();
#endif

    public void Speak()
    {
        var _t = RimuoviTagHtml(testo.text);
#if UNITY_IOS
        var lingua_selezionata = @"it-IT";
        if (PlayerPrefs.GetInt("lingua_selezionata") == 2)
            lingua_selezionata = "en-US";
        _iosSpeak(_t, lingua_selezionata);
#elif UNITY_ANDROID
        SpeakAndroid(_t, 0);
#else
        // Esempio rapido per testare l'audio su Mac Editor
        StopSpeak();

        ttsProcess = new Process();
        ttsProcess.StartInfo.FileName = "say";
        ttsProcess.StartInfo.Arguments = _t;
        ttsProcess.Start();
        //System.Diagnostics.Process.Start("say", _t);

#endif
        setPlayButton(false);
    }

    public static string RimuoviTagHtml(string input)
    {
        if (input.Contains("_________"))
        {
            var _input = input.Split("_________");
            input = _input[1];
        }
        var unicode = 9312;
        for (int i = 0; i < 20; i++)
        {
            input = input.Replace("u" + unicode.ToString("X"), "");
            unicode++;
        }
        input = new string(input.Where(c => c <= 127).ToArray());
        if (string.IsNullOrEmpty(input)) return string.Empty;

        // Rimuove tutti i tag HTML
        string result = Regex.Replace(input, "<.*?>", string.Empty);

        // Opzionale: decodifica entità come &nbsp; o &amp;
        return System.Net.WebUtility.HtmlDecode(result);
    }
    private void SpeakAndroid(string message, int tipo_chiamata)
    {
#if UNITY_ANDROID
        if (_tts != null && _ttsReady)
        {
            _tts.Call<int>("speak", message, tipo_chiamata, null, "uniqueId");
        }
        else
        {
            UnityEngine.Debug.LogWarning("TTS non ancora inizializzato!");
        }
#endif
    }

    // Listener necessario per l'inizializzazione Android
    class TTSListener : AndroidJavaProxy
    {
        private ReadForMe _owner;

        public TTSListener(ReadForMe owner) :
            base("android.speech.tts.TextToSpeech$OnInitListener")
        {
            _owner = owner;
        }

        public void onInit(int status)
        {
            if (_owner != null)
            {
                _owner._ttsReady = (status == 0);

                UnityEngine.Debug.Log(_owner._ttsReady
                    ? "TTS Android inizializzato correttamente."
                    : "Errore inizializzazione TTS Android.");
            }
        }
    }


    public void StopSpeak()
    {
        if (ReaderPanel.activeSelf)
        {
#if UNITY_IOS
            _iosStopSpeak();
#elif UNITY_ANDROID
            StopAndroid();
#else
        if (ttsProcess != null && !ttsProcess.HasExited)
        {
            ttsProcess.Kill(); // Chiude istantaneamente il processo 'say'
            ttsProcess.Dispose();
            ttsProcess = null;
        }
#endif
            //TTS.Stop();
            setPlayButton(true);
        }
    }
    // Metodo Stop per Android
    private void StopAndroid()
    {
#if UNITY_ANDROID
        if (_tts != null && _ttsReady)
        {
            _tts.Call<int>("stop");
        }
#endif
    }


    private void OnDestroy()
    {
#if UNITY_ANDROID
        if (_tts != null)
        {
            if (_ttsReady)
            {
                _tts.Call<int>("stop");
            }

            _tts.Call("shutdown");
            _tts.Dispose();
            _tts = null;
        }

        _ttsReady = false;
#endif
    }


    public void PauseSpeak()
    {
        if (ttsProcess != null && !ttsProcess.HasExited)
        {
            Process.Start("kill", "-STOP " + ttsProcess.Id);
        }
        //   TTS.Pause();
        setPlayButton(true);
    }
    private void setPlayButton(bool set)
    {
        Transform figlioIcona = Btn_play.transform.Find("Image_play");
        if (figlioIcona != null)
        {
            Image imgIcona = figlioIcona.GetComponent<Image>();

            if (imgIcona != null)
            {
                if (!set)
                {
                    Color _c = new Color();
                    if (ColorUtility.TryParseHtmlString("#E8531E", out _c))
                        imgIcona.color = _c;
                }
                else
                    imgIcona.color = Color.black;
            }
        }
        //Btn_play.gameObject.SetActive(set);
        //Btn_stop.gameObject.SetActive(!Btn_play.gameObject.activeSelf);
    }
    public void OpenCloseReader(bool open)
    {
        Container.gameObject.SetActive(!open);
        ReaderPanel.SetActive(open);
        if (open)
        {
            Color _c = new Color();
            if (ColorUtility.TryParseHtmlString("#E8531E", out _c))
                txtLabel.color = _c;
        }
    }
}
