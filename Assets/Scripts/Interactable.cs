using UnityEngine;

// Etkileşime girilebilir dünya nesneleri için temel sınıf.
public abstract class Interactable : MonoBehaviour
{
    public string prompt = "Etkileşim";
    public virtual string Prompt => prompt;
    public abstract void Interact(GameObject actor);
}
