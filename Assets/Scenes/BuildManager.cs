using UnityEngine;
// 1. NE PAS OUBLIER CETTE LIGNE : Permet d'importer le nouveau système d'input
using UnityEngine.InputSystem;

public class BuildManager : MonoBehaviour
{
    public static BuildManager instance;

    [Header("Prefabs de Tourelles")]
    public GameObject standardTurretPrefab;

    private GameObject turretToBuild;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    void Start()
    {
        turretToBuild = standardTurretPrefab;
    }

    void Update()
    {
        // 2. CORRECTION : On vérifie si le clic gauche de la souris vient d'être enfoncé
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            HandleSelection();
        }
    }

    void HandleSelection()
    {
        // 3. CORRECTION : On récupère la position de la souris via le nouveau système
        Vector2 mousePosition = Mouse.current.position.ReadValue();

        // On lance le Raycast à partir de cette position
        Ray ray = Camera.main.ScreenPointToRay(mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            Node clickedNode = hit.collider.GetComponent<Node>();

            if (clickedNode != null)
            {
                if (turretToBuild != null && !clickedNode.HasTurret())
                {
                    clickedNode.PlaceTurret(turretToBuild);
                }
            }
        }
    }

    public void SelectTurretToBuild(GameObject turretPrefab)
    {
        turretToBuild = turretPrefab;
    }
}