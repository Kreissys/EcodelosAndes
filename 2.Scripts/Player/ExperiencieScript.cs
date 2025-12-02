using UnityEngine;
using UnityEngine.UI;

public class ExperiencieScript : MonoBehaviour
{
    public Image expImage;
    public Text currentLeveltext;
    public int currentLevel;
    public float currentExperience, expTNL;

    public static ExperiencieScript instance;


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    // Inicializa la barra de experiencia al inicio
    void Start()
    {
        currentLeveltext.text = currentLevel.ToString();
        currentLevel = 1;
        expImage.fillAmount = currentExperience / expTNL; 
    }

    void Update()
    {
      
    }

    // Modifica la experiencia actual y actualiza la barra de experiencia
    public void expModifier(float experience) 
    {
        currentExperience += experience;
        expImage.fillAmount = currentExperience / expTNL;

        // Verifica si se ha alcanzado el umbral para subir de nivel
        if (currentExperience >= expTNL)
        {
            expTNL = expTNL * 2;
            currentExperience = 0;
            
            PlayerHealth.instance.maxHealth += 10f;

            Hearts.instance.maxHearts += 5;

            currentLevel++;
            currentLeveltext.text = currentLevel.ToString();
        }
    }
}
