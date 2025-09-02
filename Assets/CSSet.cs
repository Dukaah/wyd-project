// 31/08/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;

public class CustomCursor : MonoBehaviour
{
    [SerializeField] private Sprite customCursorSprite; // Sprite personalizado do cursor
    [SerializeField] private Vector2 hotspot = Vector2.zero; // Ponto de clique no cursor (hotspot)

    void Start()
    {
        if (customCursorSprite != null)
        {
            // Converte o Sprite para Texture2D
            Texture2D customCursorTexture = ConvertSpriteToTexture2D(customCursorSprite);

            if (customCursorTexture != null)
            {
                // Define o cursor personalizado
                Cursor.SetCursor(customCursorTexture, hotspot, CursorMode.Auto);
            }
            else
            {
                Debug.LogError("Falha ao converter o Sprite para Texture2D. Verifique o Sprite atribuído.");
            }
        }
        else
        {
            Debug.LogWarning("Nenhum Sprite foi atribuído ao cursor.");
        }
    }

    private Texture2D ConvertSpriteToTexture2D(Sprite sprite)
    {
        // Verifica se o Sprite possui uma textura válida
        if (sprite.texture == null)
        {
            Debug.LogError("O Sprite não possui uma textura válida.");
            return null;
        }

        // Obtém as dimensões do Sprite
        int width = (int)sprite.rect.width;
        int height = (int)sprite.rect.height;

        // Cria uma nova Texture2D com as dimensões do Sprite
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);

        // Obtém os pixels da textura original com base no retângulo do Sprite
        Color[] pixels = sprite.texture.GetPixels(
            (int)sprite.textureRect.x,
            (int)sprite.textureRect.y,
            (int)sprite.textureRect.width,
            (int)sprite.textureRect.height
        );

        // Define os pixels na nova textura
        texture.SetPixels(pixels);
        texture.Apply();

        return texture;
    }

    void OnDisable()
    {
        // Restaura o cursor padrão quando este script for desativado
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }
}