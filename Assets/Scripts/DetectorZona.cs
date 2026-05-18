using UnityEngine;

public class DetectorZona : MonoBehaviour
{
    public SelectorSemillas selector;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            selector.AbrirSelector();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            selector.CerrarSelector();
        }
    }
}