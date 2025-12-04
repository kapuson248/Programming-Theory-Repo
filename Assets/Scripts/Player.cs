using UnityEngine;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Ошибка: Требуется компонент Rigidbody для прыжка!");
            enabled = false;
        }
    }
    private void Update()
    {

    }
}
