using UnityEngine;
using UnityEngine.UI;

public class BossUI : MonoBehaviour
{
    public GameObject bossPanel; // Panel que contiene la UI del jefe
    public GameObject muros; // Objeto de muros que se activan al iniciar el combate

    public static BossUI instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    // Inicializa la UI del jefe al inicio del juego
    void Start()
    {
        bossPanel.SetActive(false);
        muros.SetActive(false);
    }

    public void BossActivator() 
    {
        bossPanel.SetActive(true);
        muros.SetActive(true);
    }

    public void BossDeActivator()
    {
        bossPanel.SetActive(false);
        muros.SetActive(false);
    }
}
