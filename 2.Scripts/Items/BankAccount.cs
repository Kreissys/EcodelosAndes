using UnityEngine;
using UnityEngine.UI;

public class BankAccount : MonoBehaviour
{
    public float bank;
    public Text bankText;

    public static BankAccount instance;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        bankText.text = "x " + bank.ToString();
    }

    public void Money(float cashCollected) 
    {
        bank += cashCollected;
        bankText.text = "x " + bank.ToString();
    }
}
