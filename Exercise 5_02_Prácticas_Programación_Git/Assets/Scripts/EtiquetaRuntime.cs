using UnityEngine;

public class EtiquetaRuntime : MonoBehaviour
{
    public string Texto { get; private set; }

    public void Configurar(string texto)
    {
        Texto = texto;
    }
}
