using UnityEngine;
using UnityEngine.EventSystems;

public class SlotDeLetra : MonoBehaviour, IDropHandler
{
    public WordGameManager manager;

    public void OnDrop(PointerEventData eventData)
    {
        GameObject letraArrastada = LetraArrastavel.itemSendoArrastado;
        if (letraArrastada == null) return;

        if (transform.childCount > 0)
        {
            return;
        }

        letraArrastada.transform.SetParent(transform);
        letraArrastada.transform.localPosition = Vector3.zero;

        manager.LetraMovida();
    }
}