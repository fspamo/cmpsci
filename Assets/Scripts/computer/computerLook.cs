using UnityEngine;
using UnityEngine.InputSystem;

public class CameraPanController : MonoBehaviour
{
    public float panSpeed = 5f;       // Dönüş hızı
    public float maxPanAngle = 30f;   // Maksimum dönüş açısı
    public float minPanAngle = 30f;   // Maksimum dönüş açısı
    public float edgeThreshold = 0.1f; // %10'luk kenar genişliği

    private Vector2 mousePosition;

    void Update()
    {
        // Fare konumunu al
        mousePosition = Mouse.current.position.ReadValue();

        // Ekran genişliğini al
        float screenWidth = Screen.width;

        // Sol kenar kontrolü (%10'luk kısım)
        if (mousePosition.x < screenWidth * edgeThreshold)
        {
            // Sola doğru döndür
            transform.Rotate(Vector3.up * -panSpeed * Time.deltaTime, Space.World);
        }
        // Sağ kenar kontrolü (%10'luk kısım)
        else if (mousePosition.x > screenWidth * (1f - edgeThreshold))
        {
            // Sağa doğru döndür
            transform.Rotate(Vector3.up * panSpeed * Time.deltaTime, Space.World);
        }

        // Dönüş açısını sınırla
        Vector3 currentRotation = transform.localEulerAngles;
        currentRotation.y = Mathf.Clamp(currentRotation.y, minPanAngle, maxPanAngle);
        transform.localEulerAngles = currentRotation;
    }
}
