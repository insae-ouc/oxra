
using UnityEngine;
using UnityEngine.InputSystem;

public class XRMenuToggle : MonoBehaviour
{
    [Header("Menu Settings")]
    [SerializeField] private GameObject menuCanvas;

    [Header("Controller Input")]
    [SerializeField] private InputActionReference toggleMenuAction;

    private void OnEnable()
    {
        if (toggleMenuAction != null)
        {
            toggleMenuAction.action.performed += OnToggleMenu;
            toggleMenuAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (toggleMenuAction != null)
        {
            toggleMenuAction.action.performed -= OnToggleMenu;
            toggleMenuAction.action.Disable();
        }
    }

    private void Start()
    {
        menuCanvas.SetActive(false);
    }

    private void OnToggleMenu(InputAction.CallbackContext context)
    {
        menuCanvas.SetActive(!menuCanvas.activeSelf);
    }
}
