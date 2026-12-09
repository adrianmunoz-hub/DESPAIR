using UnityEngine;

namespace Despair.Characters
{
    /// <summary>Parte visual de un personaje: separada de su lógica para poder cambiar el modelo.</summary>
    public interface ICharacterVisual
    {
        HumanoidBody Body { get; }
        bool Swap(GameObject modelPrefab);
    }
}
