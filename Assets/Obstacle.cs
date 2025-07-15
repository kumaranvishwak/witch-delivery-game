using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Obstacle : MonoBehaviour
{
    private EnvironmentRepeater environmentRepeater;

    private void Start()
    {
        environmentRepeater = FindObjectOfType<EnvironmentRepeater>();
        if (environmentRepeater == null)
        {
            Debug.LogWarning("EnvironmentRepeater not found in the scene!");
        }
    }

    private void Update()
    {

        if (environmentRepeater != null)
        {
            transform.Translate(Vector3.forward * environmentRepeater.moveSpeed * Time.deltaTime);
        }

        if (transform.position.z < -20f)
        {
            PoolManager.Instance.ReturnToPool(gameObject);
        }
    }
}
