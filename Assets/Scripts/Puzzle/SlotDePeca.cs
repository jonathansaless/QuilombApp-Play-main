using UnityEngine;
using UnityEngine.EventSystems;

public class SlotDePeca : MonoBehaviour, IDropHandler
{
    public PuzzleManager manager;
    public int idDoSlot;

    public void OnDrop(PointerEventData eventData)
    {
        GameObject pecaArrastada = PecaArrastavel.itemSendoArrastado;
        if (pecaArrastada == null) return;

        if (transform.childCount > 0)
        {
            return;
        }

        pecaArrastada.transform.SetParent(transform);
        pecaArrastada.transform.localPosition = Vector3.zero;

        manager.PecaMovida(pecaArrastada, this);
    }
}