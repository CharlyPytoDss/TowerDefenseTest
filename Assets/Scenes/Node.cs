using UnityEngine;

public class Node : MonoBehaviour
{
    [Header("Optionnel")]
    public Color hoverColor = Color.cyan; // Couleur quand la souris survole
    private Color startColor;
    private Renderer rend;

    // Stocke la tourelle actuellement présente sur ce cube
    private GameObject turretOnNode;

    void Start()
    {
        rend = GetComponent<Renderer>();
        startColor = rend.material.color;
    }

    // Propriété pour savoir si le cube est libre
    public bool HasTurret()
    {
        return turretOnNode != null;
    }

    // Retourne la position exacte où placer la tourelle (au-dessus du cube)
    public Vector3 GetBuildPosition()
    {
        // On prend le centre du cube et on monte de la moitié de sa hauteur (si le cube fait 1 d'échelle en Y)
        return transform.position + new Vector3(0f, 0.5f, 0f);
    }

    public void PlaceTurret(GameObject turretPrefab)
    {
        if (HasTurret())
        {
            Debug.Log("Il y a déjà une tourelle ici !");
            return;
        }

        // Instanciation de la tourelle
        turretOnNode = Instantiate(turretPrefab, GetBuildPosition(), Quaternion.identity);
    }

    // --- BONUS : Retours visuels pour le joueur ---
    void OnMouseEnter()
    {
        // Change la couleur si le cube est libre
        if (!HasTurret())
        {
            rend.material.color = hoverColor;
        }
    }

    void OnMouseExit()
    {
        rend.material.color = startColor;
    }
}