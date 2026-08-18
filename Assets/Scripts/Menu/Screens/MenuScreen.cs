using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public abstract class MenuScreen : MonoBehaviour
{
    [Header("Object to Autoselect")]
    [SerializeField] protected Selectable firstSelectedObject;

    public Selectable FirstSelectedObject => firstSelectedObject;

    public virtual void Show()
    {
        gameObject.SetActive(true);
    }

    public virtual void Hide() 
    {
        gameObject.SetActive(false);
    }

    protected virtual void OnEnable()
    {
        EventSystem.current.SetSelectedGameObject(firstSelectedObject.gameObject);
    }
}
