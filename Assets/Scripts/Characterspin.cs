using UnityEngine;

public class Characterspin : MonoBehaviour
{
    

    public float rotCamXAxisSpeed = 2;
    public float rotCamYAxisSpeed = 1.5f;

    private float eulerAngleX;
    private float eulerAngleY;

    private float limitMinX = -80;
    private float limitMaxX = 50;

    public void UpdateSpin(float mouseX, float mouseY)
    {
        eulerAngleX += mouseY * rotCamXAxisSpeed;
        eulerAngleY += mouseX * rotCamYAxisSpeed;

        eulerAngleX = ClampAngle(eulerAngleX, limitMinX, limitMaxX);

        transform.rotation = Quaternion.Euler(eulerAngleX, eulerAngleY, 0);
    }

    private void Update()
    {
        characterSpin();
    }

    private float ClampAngle(float angle, float min, float max)
    {
        if (angle < -360)
        {
            angle += 360;
        }

        if (angle > 360)
        {
            angle -= 360;
        }

        return Mathf.Clamp(angle, min, max);
    }

    private void characterSpin()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        UpdateSpin(mouseX, mouseY);
    }

}
